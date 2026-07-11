window.customerMaps = (() => {
    const maps = new Map();

    function ensureLeaflet() {
        if (!window.L) {
            throw new Error("Leaflet no se encuentra cargado.");
        }
    }

    function buildMap(elementId, options, dotNetRef) {
        ensureLeaflet();

        const container = document.getElementById(elementId);
        if (!container) {
            return;
        }

        destroy(elementId);

        const latitude = Number(options.latitude);
        const longitude = Number(options.longitude);
        const interactive = Boolean(options.interactive);
        const zoom = Number(options.zoom ?? (interactive ? 16 : 17));

        const map = L.map(container, {
            zoomControl: interactive,
            dragging: interactive,
            touchZoom: interactive,
            doubleClickZoom: interactive,
            scrollWheelZoom: false,
            boxZoom: interactive,
            keyboard: interactive,
            tap: interactive
        }).setView([latitude, longitude], zoom);

        L.tileLayer("https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png", {
            maxZoom: 19,
            attribution: "&copy; OpenStreetMap contributors"
        }).addTo(map);

        const marker = L.marker([latitude, longitude], {
            draggable: interactive
        }).addTo(map);

        const updatePosition = async (latlng) => {
            marker.setLatLng(latlng);
            map.panTo(latlng, { animate: true });

            if (interactive && dotNetRef) {
                await dotNetRef.invokeMethodAsync("OnMapPositionChanged", latlng.lat, latlng.lng);
            }
        };

        if (interactive) {
            map.on("click", async (event) => {
                await updatePosition(event.latlng);
            });

            marker.on("dragend", async () => {
                const latlng = marker.getLatLng();
                await updatePosition(latlng);
            });
        }

        requestAnimationFrame(() => map.invalidateSize());
        setTimeout(() => map.invalidateSize(), 120);
        setTimeout(() => map.invalidateSize(), 260);

        maps.set(elementId, { map, marker });
    }

    async function getBrowserLocation() {
        if (!navigator.geolocation) {
            throw new Error("El navegador no permite obtener la ubicación actual.");
        }

        return await new Promise((resolve, reject) => {
            navigator.geolocation.getCurrentPosition(
                (position) => resolve({
                    latitude: position.coords.latitude,
                    longitude: position.coords.longitude
                }),
                () => reject(new Error("No se pudo obtener la ubicación actual.")),
                {
                    enableHighAccuracy: true,
                    timeout: 10000
                }
            );
        });
    }

    function destroy(elementId) {
        const entry = maps.get(elementId);
        if (!entry) {
            return;
        }

        entry.map.off();
        entry.map.remove();
        maps.delete(elementId);
    }

    function setMarkerPosition(elementId, latitude, longitude, zoom) {
        const entry = maps.get(elementId);
        if (!entry) {
            return;
        }
        const latlng = L.latLng(latitude, longitude);
        entry.marker.setLatLng(latlng);
        entry.map.setView(latlng, zoom ?? 16);
        requestAnimationFrame(() => entry.map.invalidateSize());
        setTimeout(() => entry.map.invalidateSize(), 120);
    }

    function scrollToElement(elementId) {
        const element = document.getElementById(elementId);
        if (!element) {
            return;
        }

        requestAnimationFrame(() => {
            element.scrollIntoView({
                behavior: "smooth",
                block: "start",
                inline: "nearest"
            });
        });
    }

    return {
        initialize: buildMap,
        destroy,
        getBrowserLocation,
        setMarkerPosition,
        scrollToElement
    };
})();

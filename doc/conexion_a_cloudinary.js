/**
 * CONEXIÓN A CLOUDINARY
 * 
 * Este script demuestra cómo autenticarse y conectarse con la API de Cloudinary
 * utilizando JavaScript nativo (Node.js 18+).
 * 
 * Método de Autenticación: HTTP Basic Access Authentication
 * - Usuario: API Key
 * - Contraseña: API Secret
 */

// Credenciales de Cloudinary (Lending)
const CLOUD_NAME = 'dlzqbf8h4';
const API_KEY = '532281817324992';
const API_SECRET = 'SURm5bSYrbqv5g1ANSI8mreSVKA';

// Generar token de autenticación en formato Base64
const authHeader = 'Basic ' + Buffer.from(`${API_KEY}:${API_SECRET}`).toString('base64');

/**
 * 1. Probar Conexión y Obtener Uso de la Cuenta
 */
async function obtenerUsoCuenta() {
  const url = `https://api.cloudinary.com/v1_1/${CLOUD_NAME}/usage`;
  
  try {
    const response = await fetch(url, {
      method: 'GET',
      headers: {
        'Authorization': authHeader
      }
    });

    if (!response.ok) {
      const errorText = await response.text();
      console.error(`Error de conexión (${response.status}):`, errorText);
      return null;
    }

    const data = await response.json();
    console.log('--- ESTADO DE LA CONEXIÓN ---');
    console.log(`Plan actual: ${data.plan}`);
    console.log(`Créditos usados: ${data.credits.usage} de ${data.credits.limit}`);
    console.log(`Porcentaje de uso: ${data.credits.used_percent}%`);
    return data;
  } catch (error) {
    console.error('Error de red al conectar a Cloudinary:', error);
  }
}

/**
 * 2. Buscar y Listar Recursos en la Cuenta
 */
async function listarRecursos() {
  const url = `https://api.cloudinary.com/v1_1/${CLOUD_NAME}/resources/search`;
  
  try {
    const response = await fetch(url, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        'Authorization': authHeader
      },
      body: JSON.stringify({
        expression: '', // Expresión vacía devuelve todos los recursos
        max_results: 100 // Cantidad máxima por petición
      })
    });

    if (!response.ok) {
      const errorText = await response.text();
      console.error(`Error al listar recursos (${response.status}):`, errorText);
      return null;
    }

    const data = await response.json();
    console.log('\n--- RECURSOS ENCONTRADOS ---');
    console.log(`Total: ${data.resources.length} recursos.`);
    data.resources.forEach(res => {
      console.log(`- [${res.resource_type.toUpperCase()}] ID: ${res.public_id} (${res.format}) | URL: ${res.secure_url}`);
    });
    return data;
  } catch (error) {
    console.error('Error de red al buscar recursos:', error);
  }
}

// Ejecutar funciones de prueba
async function ejecutarPrueba() {
  await obtenerUsoCuenta();
  await listarRecursos();
}

ejecutarPrueba();

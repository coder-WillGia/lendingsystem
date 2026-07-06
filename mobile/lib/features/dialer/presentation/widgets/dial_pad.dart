// features/dialer/presentation/widgets/dial_pad.dart
// Grid de 12 teclas del marcador telefónico.
// Totalmente responsivo: usa LayoutBuilder para calcular el aspect ratio correcto.

import 'package:flutter/material.dart';
import 'dial_key.dart';

/// Definición de las 12 teclas del pad telefónico.
const List<Map<String, String>> dialPadKeys = [
  {'digit': '1', 'sub': ''},
  {'digit': '2', 'sub': 'ABC'},
  {'digit': '3', 'sub': 'DEF'},
  {'digit': '4', 'sub': 'GHI'},
  {'digit': '5', 'sub': 'JKL'},
  {'digit': '6', 'sub': 'MNO'},
  {'digit': '7', 'sub': 'PQRS'},
  {'digit': '8', 'sub': 'TUV'},
  {'digit': '9', 'sub': 'WXYZ'},
  {'digit': '*', 'sub': ''},
  {'digit': '0', 'sub': '+'},
  {'digit': '#', 'sub': ''},
];

/// Grid de 3 columnas con las 12 teclas del pad telefónico.
/// Usa LayoutBuilder para calcular el aspect ratio correcto en cualquier pantalla.
class DialPad extends StatelessWidget {
  final void Function(String digit) onDigitPressed;

  const DialPad({
    super.key,
    required this.onDigitPressed,
  });

  @override
  Widget build(BuildContext context) {
    return LayoutBuilder(
      builder: (context, constraints) {
        // Ancho de cada celda = ancho total / 3 columnas
        final cellW = constraints.maxWidth / 3;
        // Alto disponible total / 4 filas → aspecto proporcional
        final cellH = constraints.maxHeight / 4;
        // aspect ratio: cuánto de ancho tiene cada celda respecto a su alto
        final ratio = (cellW / cellH).clamp(0.8, 1.6);

        // Tamaño de fuente del dígito proporcional al tamaño de celda
        final digitFontSize = (cellH * 0.38).clamp(18.0, 32.0);
        final subFontSize   = (cellH * 0.14).clamp(7.0, 12.0);

        return GridView.count(
          crossAxisCount: 3,
          physics: const NeverScrollableScrollPhysics(),
          childAspectRatio: ratio,
          padding: EdgeInsets.zero,
          children: dialPadKeys.map((key) {
            return DialKey(
              digit: key['digit']!,
              subLabel: key['sub']!,
              digitFontSize: digitFontSize,
              subFontSize: subFontSize,
              onPressed: () => onDigitPressed(key['digit']!),
            );
          }).toList(),
        );
      },
    );
  }
}

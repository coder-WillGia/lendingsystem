import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';

import '../../../../core/routing/route_names.dart';
import '../../application/dialer_controller.dart';
import '../../domain/dialer_result.dart';
import '../widgets/call_button.dart';
import '../widgets/dial_display.dart';
import '../widgets/dial_pad.dart';

class DialerScreen extends ConsumerWidget {
  const DialerScreen({super.key});

  static const Color _pageColor    = Color(0xFFF8F8FC);
  static const Color _searchColor  = Color(0xFFECEEF7);
  static const Color _sheetColor   = Color(0xFFF1F2F8);
  static const Color _iconColor    = Color(0xFF788395);
  static const Color _dividerColor = Color(0xFFD8DCE8);

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final state      = ref.watch(dialerControllerProvider);
    final controller = ref.read(dialerControllerProvider.notifier);

    final mq     = MediaQuery.of(context);
    final sw     = mq.size.width;
    final sh     = mq.size.height;
    final isTablet = sw >= 600;

    // ── Proporciones relativas (funcionan en cualquier pantalla) ──
    final searchBarH  = sh * 0.065;          // ~50px en 768px, ~62px en 960px
    final searchBarHPad = sw * 0.06;         // padding horizontal proporcional
    final sheetH      = sh * 0.62;           // 62% del alto para el panel inferior
    final displayH    = sh * 0.10;           // 10% para la fila del display
    final callBtnSize = (sw * 0.16).clamp(56.0, 80.0); // botón verde proporcional
    final callBtnPadV = sh * 0.012;          // padding vertical del botón
    final iconSz      = (sw * 0.055).clamp(18.0, 28.0);
    final searchFontSz = (sw * 0.038).clamp(13.0, 18.0);
    final padH        = sw * 0.045;          // padding horizontal del pad

    return Scaffold(
      backgroundColor: _pageColor,
      body: SafeArea(
        child: Stack(
          children: [
            // ── Fondo: barra de búsqueda de contactos (cosmético) ──
            Positioned.fill(
              child: Column(
                children: [
                  Padding(
                    padding: EdgeInsets.fromLTRB(
                        searchBarHPad, sh * 0.022, searchBarHPad, 0),
                    child: Container(
                      height: searchBarH,
                      padding: EdgeInsets.symmetric(horizontal: sw * 0.04),
                      decoration: BoxDecoration(
                        color: _searchColor,
                        borderRadius: BorderRadius.circular(searchBarH / 2),
                      ),
                      child: Row(
                        children: [
                          Icon(Icons.search_rounded,
                              color: _iconColor, size: iconSz),
                          SizedBox(width: sw * 0.03),
                          Expanded(
                            child: Text(
                              'Search contacts',
                              style: TextStyle(
                                color: _iconColor,
                                fontSize: searchFontSz,
                                fontWeight: FontWeight.w400,
                              ),
                            ),
                          ),
                          Icon(Icons.mic_none_rounded,
                              color: _iconColor, size: iconSz * 0.9),
                          SizedBox(width: sw * 0.03),
                          Icon(Icons.more_vert_rounded,
                              color: _iconColor, size: iconSz * 0.9),
                        ],
                      ),
                    ),
                  ),
                  const Spacer(),
                ],
              ),
            ),

            // ── Panel inferior con el marcador ──
            Positioned(
              left: 0,
              right: 0,
              bottom: 0,
              child: Container(
                height: sheetH,
                decoration: const BoxDecoration(
                  color: _sheetColor,
                  border: Border(
                    top: BorderSide(color: _dividerColor, width: 1.2),
                  ),
                  boxShadow: [
                    BoxShadow(
                      color: Color(0x120F172A),
                      blurRadius: 14,
                      offset: Offset(0, -4),
                    ),
                  ],
                ),
                child: Column(
                  children: [
                    SizedBox(height: sh * 0.012),

                    // ── Fila del display: número marcado + borrar ──
                    SizedBox(
                      height: displayH,
                      child: Padding(
                        padding:
                            EdgeInsets.symmetric(horizontal: searchBarHPad),
                        child: Stack(
                          alignment: Alignment.center,
                          children: [
                            // Display centrado
                            Positioned.fill(
                              child: Center(
                                child: DialDisplay(
                                  displayedCode: state.displayedCode,
                                  showError: state.showError,
                                  fontSize: isTablet ? 44.0 : 36.0,
                                ),
                              ),
                            ),
                            // Botón de borrar (derecha)
                            Positioned(
                              right: 0,
                              child: GestureDetector(
                                onTap: () {
                                  HapticFeedback.lightImpact();
                                  controller.backspace();
                                },
                                onLongPress: () {
                                  HapticFeedback.mediumImpact();
                                  controller.clearAll();
                                },
                                child: SizedBox(
                                  width: callBtnSize * 0.6,
                                  height: callBtnSize * 0.6,
                                  child: Icon(
                                    Icons.backspace_outlined,
                                    color: _iconColor,
                                    size: iconSz,
                                  ),
                                ),
                              ),
                            ),
                          ],
                        ),
                      ),
                    ),

                    // ── Pad numérico — ocupa el espacio restante ──
                    Expanded(
                      child: Padding(
                        padding: EdgeInsets.symmetric(horizontal: padH),
                        child: DialPad(
                          onDigitPressed: (digit) {
                            HapticFeedback.lightImpact();
                            controller.addDigit(digit);
                          },
                        ),
                      ),
                    ),

                    // ── Botón de llamada verde ──
                    Padding(
                      padding: EdgeInsets.only(
                          bottom: callBtnPadV * 2 + mq.padding.bottom * 0.5),
                      child: Center(
                        child: CallButton(
                          size: callBtnSize,
                          isLoading: state.isValidating,
                          onPressed: () {
                            HapticFeedback.mediumImpact();
                            final result = controller.validate();
                            if (result is DialerSuccess) {
                              context.go(RouteNames.launcher);
                            }
                          },
                        ),
                      ),
                    ),
                  ],
                ),
              ),
            ),
          ],
        ),
      ),
    );
  }
}

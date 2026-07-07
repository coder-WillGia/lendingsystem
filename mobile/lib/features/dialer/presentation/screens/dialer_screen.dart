import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';

import '../../../../core/routing/route_names.dart';
import '../../application/dialer_controller.dart';
import '../../domain/dialer_result.dart';
import '../widgets/call_button.dart';
import '../widgets/dial_pad.dart';

class DialerScreen extends ConsumerWidget {
  const DialerScreen({super.key});

  static const Color _bgColor      = Color(0xFFF2F2F7);
  static const Color _sheetColor   = Color(0xFFEEEEF3);
  static const Color _digitColor   = Color(0xFF1C1B1F);
  static const Color _iconColor    = Color(0xFF5F6368);
  static const Color _dividerColor = Color(0xFFDADAE0);
  static const Color _errorColor   = Color(0xFFB3261E);

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final state      = ref.watch(dialerControllerProvider);
    final controller = ref.read(dialerControllerProvider.notifier);

    final mq       = MediaQuery.of(context);
    final sw       = mq.size.width;
    final sh       = mq.size.height;
    final isTablet = sw >= 600;

    // ── Proporciones responsive base ─────────────────────────────────────
    final sheetH        = sh * 0.48;                          // 48% de la pantalla para el marcador
    final displayRowH   = sheetH * 0.15;                      // Fila del número
    final padH          = sheetH * 0.60;                      // Pad numérico
    // El área restante (25%) será para el botón de llamada, donde se centrará.

    // Botón de llamada: compacto e idéntico al original
    final callBtnH      = (sheetH * 0.125).clamp(42.0, 52.0);
    final callBtnW      = callBtnH * 1.95;                    // Relación compacta para el pill
    final iconSz        = (sw * 0.048).clamp(17.0, 24.0);
    final displayFontSz = isTablet ? 38.0 : 32.0;
    final hPad          = sw * 0.04;
    final callLabelSz   = (sw * 0.035).clamp(12.0, 15.0);

    return AnnotatedRegion<SystemUiOverlayStyle>(
      value: const SystemUiOverlayStyle(
        statusBarColor: Colors.transparent,
        statusBarIconBrightness: Brightness.dark,
        statusBarBrightness: Brightness.light,
      ),
      child: Scaffold(
        backgroundColor: _bgColor,
        body: SafeArea(
          child: Stack(
            children: [

              // ── Área superior: acciones contextuales (solo cuando hay número) ──
              Positioned(
                top: 0, left: 0, right: 0,
                child: AnimatedOpacity(
                  opacity: state.displayedCode.isNotEmpty ? 1.0 : 0.0,
                  duration: const Duration(milliseconds: 200),
                  child: Padding(
                    padding: EdgeInsets.fromLTRB(sw * 0.05, sh * 0.025, sw * 0.05, 0),
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        _TopAction(icon: Icons.person_add_outlined,    label: 'Create new contact'),
                        SizedBox(height: sh * 0.016),
                        _TopAction(icon: Icons.person_search_outlined,  label: 'Add to a contact'),
                        SizedBox(height: sh * 0.016),
                        _TopAction(icon: Icons.message_outlined,        label: 'Send a message'),
                      ],
                    ),
                  ),
                ),
              ),

              // ── Panel inferior del marcador ──────────────────────────────────
              Positioned(
                left: 0, right: 0, bottom: 0,
                child: Container(
                  height: sheetH,
                  decoration: BoxDecoration(
                    color: _sheetColor,
                    border: Border(
                      top: BorderSide(color: _dividerColor, width: 1.0),
                    ),
                  ),
                  child: Column(
                    children: [

                      // ── Fila del display: número  |  ⌫ ───────────────────
                      SizedBox(
                        height: displayRowH,
                        child: Padding(
                          padding: EdgeInsets.symmetric(horizontal: hPad),
                          child: Row(
                            children: [

                              // ⋮ (solo visible cuando hay número marcado)
                              AnimatedOpacity(
                                opacity: state.displayedCode.isNotEmpty ? 1.0 : 0.0,
                                duration: const Duration(milliseconds: 150),
                                child: SizedBox(
                                  width: iconSz * 1.8,
                                  child: Icon(Icons.more_vert_rounded,
                                      color: _iconColor, size: iconSz),
                                ),
                              ),

                              // Número marcado (centro expandido)
                              Expanded(
                                child: Center(
                                  child: Column(
                                    mainAxisAlignment: MainAxisAlignment.center,
                                    children: [
                                      FittedBox(
                                        fit: BoxFit.scaleDown,
                                        child: Text(
                                          state.displayedCode,
                                          style: TextStyle(
                                            fontSize: displayFontSz,
                                            fontWeight: FontWeight.w400,
                                            color: _digitColor,
                                            letterSpacing: 4,
                                            height: 1.1,
                                          ),
                                        ),
                                      ),
                                      if (state.showError)
                                        Text(
                                          'Código inválido',
                                          style: TextStyle(
                                            fontSize: (sw * 0.027).clamp(10.0, 13.0),
                                            color: _errorColor,
                                            fontWeight: FontWeight.w500,
                                          ),
                                        ),
                                    ],
                                  ),
                                ),
                              ),

                              // ⌫ (siempre presente como en el original, inhabilitado si vacío)
                              SizedBox(
                                width: iconSz * 1.8,
                                child: GestureDetector(
                                  onTap: () {
                                    HapticFeedback.lightImpact();
                                    controller.backspace();
                                  },
                                  onLongPress: () {
                                    HapticFeedback.mediumImpact();
                                    controller.clearAll();
                                  },
                                  child: Icon(
                                    Icons.backspace_outlined,
                                    color: state.displayedCode.isEmpty
                                        ? const Color(0xFFCCCCCC)
                                        : _iconColor,
                                    size: iconSz,
                                  ),
                                ),
                              ),
                            ],
                          ),
                        ),
                      ),

                      // ── Línea separadora entre display y teclado ──
                      Container(
                        height: 1.0,
                        color: _dividerColor,
                      ),

                      // ── Pad numérico (60% del panel) ──────────────────────
                      SizedBox(
                        height: padH,
                        child: Padding(
                          padding: EdgeInsets.fromLTRB(hPad, sh * 0.002, hPad, 0),
                          child: DialPad(
                            onDigitPressed: (digit) {
                              HapticFeedback.lightImpact();
                              controller.addDigit(digit);
                            },
                          ),
                        ),
                      ),

                      // ── Área del botón de llamada (Centrada en el espacio restante) ──
                      Expanded(
                        child: Container(
                          alignment: Alignment.center,
                          padding: EdgeInsets.only(bottom: mq.padding.bottom * 0.5),
                          child: CallButton(
                            width: callBtnW,
                            height: callBtnH,
                            labelFontSize: callLabelSz,
                            isLoading: state.isValidating,
                            onPressed: () async {
                              HapticFeedback.mediumImpact();
                              final result = await controller.validate();
                              if (context.mounted && result is DialerSuccess) {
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
      ),
    );
  }
}

class _TopAction extends StatelessWidget {
  final IconData icon;
  final String label;
  const _TopAction({required this.icon, required this.label});

  @override
  Widget build(BuildContext context) {
    final sw = MediaQuery.of(context).size.width;
    return Row(
      children: [
        Icon(icon, color: const Color(0xFF5F6368),
            size: (sw * 0.052).clamp(17.0, 24.0)),
        SizedBox(width: sw * 0.04),
        Text(label,
          style: TextStyle(
            fontSize: (sw * 0.037).clamp(12.0, 16.0),
            color: const Color(0xFF1A73E8),
            fontWeight: FontWeight.w400,
          )),
      ],
    );
  }
}

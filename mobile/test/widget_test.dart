import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:lendingsystem_mobile/main.dart';

void main() {
  testWidgets('App arranca sin errores', (WidgetTester tester) async {
    await tester.pumpWidget(
      const ProviderScope(
        child: LendingSystemApp(),
      ),
    );
    expect(find.byType(LendingSystemApp), findsOneWidget);
  });
}

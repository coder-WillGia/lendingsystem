// features/auth/application/auth_state.dart
import '../data/auth_repository.dart';

abstract class AuthState {
  const AuthState();
}

class AuthInitial extends AuthState {
  const AuthInitial();
}

class AuthLoading extends AuthState {
  const AuthLoading();
}

class AuthAuthenticated extends AuthState {
  final LoginApkResponse response;
  final String appVersion;

  const AuthAuthenticated({
    required this.response,
    required this.appVersion,
  });
}

class AuthBlocked extends AuthState {
  final String errorMessage;

  const AuthBlocked({required this.errorMessage});
}

class AuthUnauthenticated extends AuthState {
  const AuthUnauthenticated();
}

class AppUrls {
  // Vì bạn chạy Flutter Web, dùng localhost. Nếu Android Emulator dùng 10.0.2.2
  static const String baseUrl = 'http://localhost:5277/api';

  static const String login = '$baseUrl/auth/login';
  static const String userProfile = '$baseUrl/auth/me'; // Phải có dòng này
}

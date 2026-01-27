import 'package:flutter/material.dart';
import 'package:dio/dio.dart';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import '../models/user_model.dart';
import '../services/api_service.dart';
import '../core/constants/app_urls.dart';

class AuthProvider with ChangeNotifier {
  UserModel? _user;
  bool _isLoading = false;
  final _storage = const FlutterSecureStorage();
  final ApiService _apiService = ApiService();

  UserModel? get user => _user;
  bool get isLoading => _isLoading;

  // 1. Hàm Đăng nhập
  Future<bool> login(String email, String password) async {
    _isLoading = true;
    notifyListeners();

    try {
      final response = await _apiService.dio.post(
        AppUrls.login,
        data: {'email': email, 'password': password},
      );

      if (response.statusCode == 200) {
        _user = UserModel.fromJson(response.data);
        if (_user?.token != null) {
          await _storage.write(key: 'jwt_token', value: _user!.token);
        }
        _isLoading = false;
        notifyListeners();
        return true;
      }
    } on DioException catch (e) {
      print("Login Error: ${e.response?.data}");
    }

    _isLoading = false;
    notifyListeners();
    return false;
  }

  // 2. Hàm lấy thông tin Current User (Hết lỗi đỏ)
  Future<void> getCurrentUser() async {
    try {
      // Đã xóa phần  gây lỗi
      final response = await _apiService.dio.get(AppUrls.userProfile);

      if (response.statusCode == 200) {
        _user = UserModel.fromJson(response.data);
        notifyListeners();
      }
    } on DioException catch (e) {
      print("Lỗi lấy Profile: ${e.response?.statusCode}");
    }
  }

  Future<void> logout() async {
    await _storage.delete(key: 'jwt_token');
    _user = null;
    notifyListeners();
  }
}

class UserModel {
  final String id;
  final String fullName;
  final String email;
  final double walletBalance;
  final String? token; // Token trả về khi login

  UserModel({
    required this.id,
    required this.fullName,
    required this.email,
    required this.walletBalance,
    this.token,
  });

  // Factory để tạo object từ JSON
  factory UserModel.fromJson(Map<String, dynamic> json) {
    return UserModel(
      id: json['id'] ?? '',
      fullName:
          json['fullName'] ??
          'User', // Sửa 'fullName' nếu backend trả về tên khác
      email: json['email'] ?? '',
      walletBalance: (json['walletBalance'] ?? 0).toDouble(),
      token: json['token'], // Trường chứa JWT token
    );
  }
}

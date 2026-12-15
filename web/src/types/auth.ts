export interface User {
  id: string;
  email: string;
  displayName: string;
}

/** Response của POST /auth/login và /auth/refresh. Chỉ dùng phía server, không gửi về trình duyệt. */
export interface AuthResult {
  accessToken: string;
  accessTokenExpiresAt: string;
  refreshToken: string;
  refreshTokenExpiresAt: string;
  user: User;
}

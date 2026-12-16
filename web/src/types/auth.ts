export interface User {
  id: string;
  email: string;
  displayName: string;
}

/** Response của POST /auth/login. Chỉ dùng phía server, không gửi về trình duyệt. */
export interface AuthResult {
  accessToken: string;
  accessTokenExpiresAt: string;
  refreshToken: string;
  refreshTokenExpiresAt: string;
  user: User;
}

/** Response của POST /auth/refresh. Chỉ dùng phía server. */
export interface RefreshResult {
  accessToken: string;
  accessTokenExpiresAt: string;
  /** `null` khi một request khác đã đổi token này trước: giữ nguyên cookie refresh đang có. */
  refreshToken: string | null;
  refreshTokenExpiresAt: string;
}

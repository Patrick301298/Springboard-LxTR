import "server-only";
import type { AuthResult, RefreshResult } from "@/types/auth";

export const ACCESS_COOKIE = "kanban_access";
export const REFRESH_COOKIE = "kanban_refresh";

/** Cho cookie hết hạn trước token một chút, để token không hết hạn giữa đường tới API. */
const EXPIRY_MARGIN_MS = 30_000;

const baseOptions = {
  httpOnly: true, // JavaScript trong trang không đọc được, nên XSS không lấy được token.
  sameSite: "lax", // Trang khác không gửi kèm cookie này khi POST sang đây.
  secure: process.env.NODE_ENV === "production",
  path: "/",
} as const;

/**
 * Cookie access tự biến mất khi token sắp hết hạn. Nhờ vậy "không có cookie access" đồng nghĩa
 * với "cần refresh", không phải giải mã JWT để biết.
 *
 * Không có refresh token mới thì không đụng tới cookie refresh: response của request đã đổi token
 * có thể về trước hoặc sau response này, ghi đè là mất token mới.
 */
export function toSessionCookies(auth: AuthResult | RefreshResult) {
  const access = {
    ...baseOptions,
    name: ACCESS_COOKIE,
    value: auth.accessToken,
    expires: new Date(Date.parse(auth.accessTokenExpiresAt) - EXPIRY_MARGIN_MS),
  };
  if (auth.refreshToken === null) return [access];

  return [
    access,
    {
      ...baseOptions,
      name: REFRESH_COOKIE,
      value: auth.refreshToken,
      expires: new Date(auth.refreshTokenExpiresAt),
    },
  ];
}

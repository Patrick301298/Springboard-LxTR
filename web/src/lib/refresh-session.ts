import "server-only";
import type { AuthResult } from "@/types/auth";
import { callApi } from "./api";
import { singleFlight } from "./single-flight";

/**
 * Đổi refresh token lấy cặp token mới. Trả về `null` nếu phiên không còn hợp lệ,
 * ném lỗi nếu API không trả lời được (khi đó phiên có thể vẫn còn tốt).
 *
 * API coi một refresh token bị dùng lần hai là dấu hiệu bị trộm và hủy cả phiên. Trong khi đó
 * mở một trang có thể gửi nhiều request cùng lúc với cùng cookie, và tab khác vẫn gửi cookie cũ
 * cho tới khi nhận được response đầu tiên. Vì vậy phải gộp lại và giữ kết quả thêm một lúc.
 */
export const refreshSession = singleFlight<AuthResult | null>(async (refreshToken) => {
  const response = await callApi("/auth/refresh", {
    method: "POST",
    body: JSON.stringify({ refreshToken }),
  });

  if (response.ok) return response.json();
  if (response.status === 400 || response.status === 401) return null;
  throw new Error(`Refresh thất bại: API trả về ${response.status}.`);
}, 30_000);

import "server-only";
import type { RefreshResult } from "@/types/auth";
import { callApi } from "./api";
import { singleFlight } from "./single-flight";

/**
 * Đổi refresh token lấy token mới. Trả về `null` nếu phiên không còn hợp lệ,
 * ném lỗi nếu API không trả lời được (khi đó phiên có thể vẫn còn tốt).
 *
 * Mở một trang có thể gửi nhiều request cùng lúc với cùng cookie. Gộp lại ở đây chỉ để đỡ gọi API:
 * khi Next chạy nhiều instance thì việc gộp không còn đủ, lúc đó API tự lo bằng cách vẫn nhận token
 * vừa đổi trong 30 giây.
 */
export const refreshSession = singleFlight<RefreshResult | null>(async (refreshToken) => {
  const response = await callApi("/auth/refresh", {
    method: "POST",
    body: JSON.stringify({ refreshToken }),
  });

  if (response.ok) return response.json();
  if (response.status === 400 || response.status === 401) return null;
  throw new Error(`Refresh thất bại: API trả về ${response.status}.`);
}, 30_000);

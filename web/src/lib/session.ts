import "server-only";
import { io } from "next/cache";
import { cookies } from "next/headers";
import { redirect } from "next/navigation";
import { cache } from "react";
import type { User } from "@/types/auth";
import { callApi } from "./api";
import { withReturnTo } from "./return-to";
import { ACCESS_COOKIE, REFRESH_COOKIE } from "./session-cookies";

/** Access token của request hiện tại, `null` nếu chưa đăng nhập. */
async function getAccessToken(): Promise<string | null> {
  const cookieStore = await cookies();
  // Với partialPrefetching, Next chạy qua được cookies() ngay cả khi dựng sẵn trang để prefetch. Dừng ở đây,
  // vì phần sau gọi API theo từng người dùng, có đọc giờ hệ thống nên không được chạy lúc dựng sẵn.
  await io();
  const accessToken = cookieStore.get(ACCESS_COOKIE)?.value;
  if (accessToken) return accessToken;

  // proxy.ts đã refresh trước khi tới đây. Còn refresh token mà thiếu access token nghĩa là
  // API đang lỗi, không phải người dùng đã đăng xuất.
  if (cookieStore.has(REFRESH_COOKIE)) throw new Error("Không làm mới được phiên đăng nhập.");
  return null;
}

/** User đã được API xác nhận, `null` nếu chưa đăng nhập. Nhiều component gọi chỉ tốn một request. */
export const getCurrentUser = cache(async (): Promise<User | null> => {
  const accessToken = await getAccessToken();
  if (!accessToken) return null;

  const response = await callApi("/auth/me", { accessToken });
  if (response.ok) return response.json();
  if (response.status === 401) return null;
  throw new Error(`Không lấy được user: API trả về ${response.status}.`);
});

/**
 * GET dữ liệu của người đang đăng nhập, dùng trong Server Component. Chưa đăng nhập thì chuyển tới
 * /login. Trả về `null` khi API báo 404, tức là không tồn tại hoặc không có quyền xem.
 *
 * @param returnTo Trang cần quay lại sau khi đăng nhập, xem `withReturnTo`.
 *
 * Kiểm tra ở proxy.ts chỉ để chuyển trang sớm, đây mới là lớp bảo vệ của trang.
 */
export async function getAsUser<T>(path: string, returnTo: string | null = null): Promise<T | null> {
  const accessToken = await getAccessToken();
  if (!accessToken) redirect(withReturnTo("/login", returnTo));

  const response = await callApi(path, { accessToken });
  if (response.ok) return response.json();
  if (response.status === 401) redirect(withReturnTo("/login", returnTo));
  if (response.status === 404) return null;
  throw new Error(`GET ${path}: API trả về ${response.status}.`);
}

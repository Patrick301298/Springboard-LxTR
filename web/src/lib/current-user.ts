import "server-only";
import { cookies } from "next/headers";
import { redirect } from "next/navigation";
import { cache } from "react";
import type { User } from "@/types/auth";
import { callApi } from "./api";
import { ACCESS_COOKIE, REFRESH_COOKIE } from "./session-cookies";

/** User đã được API xác nhận, `null` nếu chưa đăng nhập. Nhiều component gọi chỉ tốn một request. */
export const getCurrentUser = cache(async (): Promise<User | null> => {
  const cookieStore = await cookies();
  const accessToken = cookieStore.get(ACCESS_COOKIE)?.value;

  if (!accessToken) {
    // proxy.ts đã refresh trước khi tới đây. Còn refresh token mà thiếu access token nghĩa là
    // API đang lỗi, không phải người dùng đã đăng xuất.
    if (cookieStore.has(REFRESH_COOKIE)) throw new Error("Không làm mới được phiên đăng nhập.");
    return null;
  }

  const response = await callApi("/auth/me", { accessToken });
  if (response.ok) return response.json();
  if (response.status === 401) return null;
  throw new Error(`Không lấy được user: API trả về ${response.status}.`);
});

/** Dùng trong trang cần đăng nhập. Kiểm tra ở proxy.ts chỉ để chuyển trang sớm, đây mới là lớp bảo vệ. */
export async function requireUser(): Promise<User> {
  return (await getCurrentUser()) ?? redirect("/login");
}

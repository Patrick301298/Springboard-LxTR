import { cookies } from "next/headers";
import { callApi } from "@/lib/api";
import { ACCESS_COOKIE, REFRESH_COOKIE } from "@/lib/session-cookies";

export async function POST(): Promise<Response> {
  const cookieStore = await cookies();
  const refreshToken = cookieStore.get(REFRESH_COOKIE)?.value;

  if (refreshToken) {
    try {
      await callApi("/auth/logout", { method: "POST", body: JSON.stringify({ refreshToken }) });
    } catch (error) {
      // Vẫn xóa cookie: API lỗi thì người dùng vẫn phải đăng xuất được khỏi máy này.
      console.error("Không hủy được phiên trên API", error);
    }
  }

  cookieStore.delete(ACCESS_COOKIE);
  cookieStore.delete(REFRESH_COOKIE);
  return new Response(null, { status: 204 });
}

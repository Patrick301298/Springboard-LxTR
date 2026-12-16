import { NextResponse, type NextRequest } from "next/server";
import { refreshSession } from "@/lib/refresh-session";
import { withReturnTo } from "@/lib/return-to";
import { ACCESS_COOKIE, REFRESH_COOKIE, toSessionCookies } from "@/lib/session-cookies";

const PUBLIC_PATHS = ["/login", "/register"];

/**
 * Làm mới phiên trước khi request tới trang hoặc route handler. Phải làm ở đây vì Server Component
 * không set được cookie.
 */
export async function proxy(request: NextRequest) {
  const newCookies = await refreshIfNeeded(request);

  const hasSession = request.cookies.has(ACCESS_COOKIE) || request.cookies.has(REFRESH_COOKIE);
  const { pathname } = request.nextUrl;
  const needsLogin = !hasSession && !PUBLIC_PATHS.includes(pathname) && !pathname.startsWith("/api/");

  const response = needsLogin
    ? NextResponse.redirect(new URL(withReturnTo("/login", pathname), request.url))
    : // Chuyển tiếp header đã sửa, để trang phía sau thấy token mới ngay trong request này.
      NextResponse.next({ request: { headers: request.headers } });

  if (newCookies === "cleared") {
    response.cookies.delete(ACCESS_COOKIE);
    response.cookies.delete(REFRESH_COOKIE);
  } else {
    newCookies.forEach((cookie) => response.cookies.set(cookie));
  }
  return response;
}

async function refreshIfNeeded(request: NextRequest) {
  const refreshToken = request.cookies.get(REFRESH_COOKIE)?.value;
  if (request.cookies.has(ACCESS_COOKIE) || !refreshToken) return [];

  try {
    const auth = await refreshSession(refreshToken);
    if (!auth) {
      request.cookies.delete(REFRESH_COOKIE);
      return "cleared";
    }

    const cookies = toSessionCookies(auth);
    cookies.forEach(({ name, value }) => request.cookies.set(name, value));
    return cookies;
  } catch (error) {
    // API tạm lỗi: giữ nguyên cookie để lần sau thử lại, không bắt người dùng đăng nhập lại.
    console.error("Không làm mới được phiên đăng nhập", error);
    return [];
  }
}

export const config = {
  // Bỏ qua file tĩnh, gồm icon và ảnh xem trước link: trang khác tải chúng mà không đăng nhập. Bỏ qua cả /api/auth vì các route đó tự set cookie, proxy set thêm sẽ ghi đè lẫn nhau.
  matcher: ["/((?!_next/static|_next/image|favicon.ico|icon.svg|apple-icon.png|opengraph-image.png|api/auth/).*)"],
};

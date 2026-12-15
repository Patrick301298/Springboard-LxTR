import "server-only";
import { cookies } from "next/headers";
import type { AuthResult } from "@/types/auth";
import type { ProblemDetails } from "@/types/problem-details";
import { callApi } from "./api";
import { toSessionCookies } from "./session-cookies";

export function problem(status: number, detail: string): Response {
  return Response.json({ status, detail } satisfies ProblemDetails, { status });
}

/**
 * Bọc route handler nhận JSON. Form ở trang khác không gửi được Content-Type này nếu chưa qua
 * CORS preflight, nên không thể ép trình duyệt đăng nhập vào tài khoản của kẻ tấn công.
 */
export function jsonRoute(handle: (body: string) => Promise<Response>) {
  return async (request: Request): Promise<Response> => {
    if (request.headers.get("content-type")?.split(";")[0].trim() !== "application/json") {
      return problem(415, "Chỉ nhận JSON.");
    }

    try {
      return await handle(await request.text());
    } catch (error) {
      console.error("Gọi API thất bại", error);
      return problem(502, "Không kết nối được máy chủ, hãy thử lại sau.");
    }
  };
}

/** Chuyển nguyên lỗi của API về trình duyệt. */
export async function forwardError(response: Response): Promise<Response> {
  return new Response(await response.text(), {
    status: response.status,
    headers: { "Content-Type": response.headers.get("content-type") ?? "application/problem+json" },
  });
}

/** Đăng nhập và lưu token vào cookie. Trình duyệt chỉ nhận về thông tin user, không nhận token. */
export async function logIn(credentials: string): Promise<Response> {
  const response = await callApi("/auth/login", { method: "POST", body: credentials });
  if (!response.ok) return forwardError(response);

  const auth: AuthResult = await response.json();
  const cookieStore = await cookies();
  toSessionCookies(auth).forEach((cookie) => cookieStore.set(cookie));
  return Response.json(auth.user);
}

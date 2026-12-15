import "server-only";
import { cookies } from "next/headers";
import type { AuthResult } from "@/types/auth";
import { callApi } from "./api";
import { forward, isJson, problem, withApiErrors } from "./bff";
import { toSessionCookies } from "./session-cookies";

/** Bọc route handler nhận JSON. */
export function jsonRoute(handle: (body: string) => Promise<Response>) {
  return async (request: Request): Promise<Response> =>
    isJson(request)
      ? withApiErrors(async () => handle(await request.text()))
      : problem(415, "Chỉ nhận JSON.");
}

/** Đăng nhập và lưu token vào cookie. Trình duyệt chỉ nhận về thông tin user, không nhận token. */
export async function logIn(credentials: string): Promise<Response> {
  const response = await callApi("/auth/login", { method: "POST", body: credentials });
  if (!response.ok) return forward(response);

  const auth: AuthResult = await response.json();
  const cookieStore = await cookies();
  toSessionCookies(auth).forEach((cookie) => cookieStore.set(cookie));
  return Response.json(auth.user);
}

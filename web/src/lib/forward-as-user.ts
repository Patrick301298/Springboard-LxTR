import "server-only";
import { cookies } from "next/headers";
import { callApi, type ApiMethod } from "./api";
import { forward, isJson, problem, withApiErrors } from "./bff";
import { MUTATION_ID_HEADER } from "./mutation-id";
import { ACCESS_COOKIE } from "./session-cookies";

/** Mọi đoạn path của API đều là chữ, số, GUID hoặc mã mời. Nhờ vậy ".." không thoát ra ngoài được. */
const SAFE_SEGMENT = /^[\w-]+$/;

/**
 * Chuyển request sang API, gắn access token lấy từ cookie. Không kiểm tra quyền ở đây: API làm việc đó.
 *
 * @param segments Các đoạn của path, ví dụ `["boards", id]`.
 */
export async function forwardAsUser(request: Request, method: ApiMethod, segments: string[]): Promise<Response> {
  if (!segments.every((segment) => SAFE_SEGMENT.test(segment))) return problem(404, "Không tìm thấy.");

  const hasBody = method !== "GET" && method !== "DELETE";
  if (hasBody && !isJson(request)) return problem(415, "Chỉ nhận JSON.");

  // proxy.ts đã refresh nếu cần, nên không có token nghĩa là chưa đăng nhập.
  const accessToken = (await cookies()).get(ACCESS_COOKIE)?.value;
  if (!accessToken) return problem(401, "Bạn cần đăng nhập lại.");

  return withApiErrors(async () =>
    forward(
      await callApi(`/${segments.join("/")}${new URL(request.url).search}`, {
        method,
        accessToken,
        mutationId: request.headers.get(MUTATION_ID_HEADER),
        body: hasBody ? await request.text() : undefined,
      }),
    ),
  );
}

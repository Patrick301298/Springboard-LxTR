import { cookies } from "next/headers";
import { callApi, type ApiMethod } from "@/lib/api";
import { forward, isJson, problem, withApiErrors } from "@/lib/bff";
import { ACCESS_COOKIE } from "@/lib/session-cookies";

/** Mọi đoạn path của API board đều là chữ, số hoặc GUID. Nhờ vậy ".." không thoát ra khỏi /boards được. */
const SAFE_SEGMENT = /^[\w-]+$/;

/**
 * Chuyển /api/boards/... sang /boards/... của API, gắn access token lấy từ cookie.
 * Không kiểm tra quyền ở đây: API làm việc đó.
 */
function forwardTo(method: ApiMethod) {
  return async (request: Request, { params }: RouteContext<"/api/boards/[[...path]]">): Promise<Response> => {
    const { path = [] } = await params;
    if (!path.every((segment) => SAFE_SEGMENT.test(segment))) return problem(404, "Không tìm thấy.");

    const hasBody = method !== "GET" && method !== "DELETE";
    if (hasBody && !isJson(request)) return problem(415, "Chỉ nhận JSON.");

    // proxy.ts đã refresh nếu cần, nên không có token nghĩa là chưa đăng nhập.
    const accessToken = (await cookies()).get(ACCESS_COOKIE)?.value;
    if (!accessToken) return problem(401, "Bạn cần đăng nhập lại.");

    return withApiErrors(async () =>
      forward(
        await callApi(["/boards", ...path].join("/"), {
          method,
          accessToken,
          body: hasBody ? await request.text() : undefined,
        }),
      ),
    );
  };
}

export const GET = forwardTo("GET");
export const POST = forwardTo("POST");
export const PUT = forwardTo("PUT");
export const PATCH = forwardTo("PATCH");
export const DELETE = forwardTo("DELETE");

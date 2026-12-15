import "server-only";
import type { ProblemDetails } from "@/types/problem-details";

/** Các hàm dùng chung cho route handler đứng giữa trình duyệt và API. */

export function problem(status: number, detail: string): Response {
  return Response.json({ status, detail } satisfies ProblemDetails, { status });
}

/**
 * Form ở trang khác không gửi được Content-Type này nếu chưa qua CORS preflight, nên kiểm tra nó
 * là đủ để chặn CSRF cho các request có body.
 */
export function isJson(request: Request): boolean {
  return request.headers.get("content-type")?.split(";")[0].trim() === "application/json";
}

/** Chạy `handle`, đổi lỗi kết nối tới API thành 502. */
export async function withApiErrors(handle: () => Promise<Response>): Promise<Response> {
  try {
    return await handle();
  } catch (error) {
    console.error("Gọi API thất bại", error);
    return problem(502, "Không kết nối được máy chủ, hãy thử lại sau.");
  }
}

/** Chuyển response của API về trình duyệt. Chỉ giữ status, body và Content-Type. */
export async function forward(response: Response): Promise<Response> {
  const body = await response.text();
  const contentType = response.headers.get("content-type");

  return new Response(body || null, {
    status: response.status,
    headers: contentType ? { "Content-Type": contentType } : undefined,
  });
}

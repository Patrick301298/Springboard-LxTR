import type { ProblemDetails } from "@/types/problem-details";
import { MUTATION_ID_HEADER, newMutationId } from "./mutation-id";

/** Lỗi có thể hiện cho người dùng. `status` là 0 khi không kết nối được. */
export class ApiError extends Error {
  readonly status: number;
  readonly fieldErrors: Record<string, string[]>;

  constructor(status: number, problem: ProblemDetails) {
    const fieldErrors = problem.errors ?? {};
    const firstFieldError = Object.values(fieldErrors)[0]?.[0];
    super(problem.detail ?? firstFieldError ?? "Có lỗi xảy ra, hãy thử lại.");
    this.name = "ApiError";
    this.status = status;
    this.fieldErrors = fieldErrors;
  }
}

/** Gọi route handler của Next.js từ trình duyệt. Mọi thất bại đều ném `ApiError`. */
export async function requestApi<T>(
  method: "GET" | "POST" | "PUT" | "PATCH" | "DELETE",
  url: string,
  body?: unknown,
): Promise<T> {
  const headers = new Headers();
  if (body !== undefined) headers.set("Content-Type", "application/json");
  const mutationId = method === "GET" ? undefined : newMutationId();
  if (mutationId) headers.set(MUTATION_ID_HEADER, mutationId);

  let response: Response;
  try {
    response = await fetch(url, {
      method,
      headers,
      body: body === undefined ? undefined : JSON.stringify(body),
    });
  } catch {
    throw new ApiError(0, { detail: "Không kết nối được, hãy thử lại." });
  }

  // 204 không có body. Lỗi bất thường (ví dụ từ proxy phía trước) có thể không phải JSON.
  const data = response.status === 204 ? undefined : await response.json().catch(() => ({}));
  if (!response.ok) throw new ApiError(response.status, data);
  return data;
}

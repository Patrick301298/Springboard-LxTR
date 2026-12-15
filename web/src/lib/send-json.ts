import type { ProblemDetails } from "@/types/problem-details";

export type SendResult<T> = { ok: true; data: T } | { ok: false; problem: ProblemDetails };

/** Gửi JSON từ trình duyệt tới route handler của Next.js. Không ném lỗi, kể cả khi mất mạng. */
export async function sendJson<T>(method: "POST" | "PUT" | "PATCH", url: string, body: unknown): Promise<SendResult<T>> {
  try {
    const response = await fetch(url, {
      method,
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(body),
    });
    // 204 không có body.
    const data = response.status === 204 ? undefined : await response.json();
    return response.ok ? { ok: true, data } : { ok: false, problem: data };
  } catch {
    return { ok: false, problem: { detail: "Không kết nối được, hãy thử lại." } };
  }
}

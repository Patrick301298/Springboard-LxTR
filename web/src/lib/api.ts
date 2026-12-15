import "server-only";
import { MUTATION_ID_HEADER } from "./mutation-id";

const TIMEOUT_MS = 10_000;

export type ApiMethod = "GET" | "POST" | "PUT" | "PATCH" | "DELETE";

interface ApiRequest {
  method?: ApiMethod;
  /** Chuỗi JSON. */
  body?: string;
  accessToken?: string;
  /** Id do trình duyệt tạo, API gửi lại trong sự kiện realtime. */
  mutationId?: string | null;
}

/** Gọi API .NET từ server của Next.js. Ném lỗi khi không kết nối được hoặc quá thời gian chờ. */
export function callApi(
  path: string,
  { method = "GET", body, accessToken, mutationId }: ApiRequest = {},
): Promise<Response> {
  const baseUrl = process.env.API_URL;
  if (!baseUrl) {
    throw new Error("Thiếu API_URL. Hãy copy web/.env.example thành web/.env.local.");
  }

  const headers = new Headers();
  if (body !== undefined) headers.set("Content-Type", "application/json");
  if (accessToken) headers.set("Authorization", `Bearer ${accessToken}`);
  if (mutationId) headers.set(MUTATION_ID_HEADER, mutationId);

  return fetch(new URL(path, baseUrl), {
    method,
    headers,
    body,
    cache: "no-store",
    signal: AbortSignal.timeout(TIMEOUT_MS),
  });
}

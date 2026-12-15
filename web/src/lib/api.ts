import "server-only";

const TIMEOUT_MS = 10_000;

export type ApiMethod = "GET" | "POST" | "PUT" | "PATCH" | "DELETE";

interface ApiRequest {
  method?: ApiMethod;
  /** Chuỗi JSON. */
  body?: string;
  accessToken?: string;
}

/** Gọi API .NET từ server của Next.js. Ném lỗi khi không kết nối được hoặc quá thời gian chờ. */
export function callApi(path: string, { method = "GET", body, accessToken }: ApiRequest = {}): Promise<Response> {
  const baseUrl = process.env.API_URL;
  if (!baseUrl) {
    throw new Error("Thiếu API_URL. Hãy copy web/.env.example thành web/.env.local.");
  }

  const headers = new Headers();
  if (body !== undefined) headers.set("Content-Type", "application/json");
  if (accessToken) headers.set("Authorization", `Bearer ${accessToken}`);

  return fetch(new URL(path, baseUrl), {
    method,
    headers,
    body,
    cache: "no-store",
    signal: AbortSignal.timeout(TIMEOUT_MS),
  });
}

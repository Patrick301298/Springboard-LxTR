import { forwardAsUser } from "@/lib/forward-as-user";
import type { RealtimeTicket } from "@/types/realtime";

/**
 * Ticket để trình duyệt nối thẳng tới API, vì route handler của Next không chuyển tiếp được WebSocket.
 * Access token vẫn nằm trong cookie httpOnly: trình duyệt chỉ cầm ticket, thứ không gọi được API.
 */
export async function POST(request: Request): Promise<Response> {
  const response = await forwardAsUser(request, "POST", ["realtime", "ticket"]);
  if (!response.ok) return response;

  const { token }: { token: string } = await response.json();
  const url = new URL("/hubs/board", process.env.PUBLIC_API_URL || process.env.API_URL).href;
  return Response.json({ url, token } satisfies RealtimeTicket);
}

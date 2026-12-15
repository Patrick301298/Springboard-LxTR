import { ApiError, requestApi } from "@/lib/api-client";
import type { OpenConnection } from "@/lib/keep-connected";
import type { BoardChangedMessage, BoardViewer, PresenceChangedMessage, RealtimeTicket } from "@/types/realtime";

interface BoardConnectionOptions {
  boardId: string;
  onChanged: (message: BoardChangedMessage) => void;
  onViewers: (viewers: BoardViewer[]) => void;
  signal: AbortSignal;
}

/**
 * Mở một kết nối SignalR và vào group của board.
 *
 * @returns `null` nếu không được xem board nữa hoặc đã hết phiên đăng nhập.
 */
export async function openBoardConnection({
  boardId,
  onChanged,
  onViewers,
  signal,
}: BoardConnectionOptions): Promise<OpenConnection | null> {
  // Chỉ tải thư viện khi mở board, và không chạy nó trên server.
  const { HttpTransportType, HubConnectionBuilder, LogLevel } = await import("@microsoft/signalr");

  let ticket: RealtimeTicket;
  try {
    ticket = await requestApi<RealtimeTicket>("POST", "/api/realtime/ticket", {});
  } catch (error) {
    if (error instanceof ApiError && error.status === 401) return null;
    throw error;
  }
  if (signal.aborted) return null;

  const connection = new HubConnectionBuilder()
    .withUrl(ticket.url, {
      accessTokenFactory: () => ticket.token,
      // Nối thẳng WebSocket. Nhờ bỏ bước negotiate, API không cần mở CORS và sau này chạy nhiều máy chủ
      // không cần sticky session. Đổi lại, mạng nào chặn WebSocket thì không có realtime.
      transport: HttpTransportType.WebSockets,
      skipNegotiation: true,
    })
    // Mất kết nối là chuyện bình thường và đã hiện trên giao diện.
    .configureLogging(LogLevel.None)
    .build();

  connection.on("BoardChanged", onChanged);

  // Đếm lại theo từng kết nối, vì server khởi động lại thì revision cũng về 0.
  let revision = 0;
  connection.on("PresenceChanged", (message: PresenceChangedMessage) => {
    if (signal.aborted || message.revision <= revision) return;
    revision = message.revision;
    onViewers(message.viewers);
  });

  const closed = new Promise<void>((resolve) => connection.onclose(() => resolve()));
  const stop = () => void connection.stop();
  signal.addEventListener("abort", stop, { once: true });
  void closed.then(() => signal.removeEventListener("abort", stop));

  try {
    await connection.start();
    if (await connection.invoke<boolean>("JoinBoard", boardId)) return { closed };
  } catch (error) {
    await connection.stop();
    throw error;
  }
  await connection.stop();
  return null;
}

const MAX_DELAY_MS = 15_000;

/** Kết nối đang mở. `closed` xong khi nó đứt, vì bất cứ lý do gì. */
export interface OpenConnection {
  closed: Promise<void>;
}

interface KeepConnectedOptions {
  /** Mở một kết nối mới. Trả `null` nghĩa là không được phép kết nối nữa, đừng thử lại. */
  connect: () => Promise<OpenConnection | null>;
  onStatus: (online: boolean) => void;
  signal: AbortSignal;
  /** Thay được để test không phải chờ thật. */
  wait?: (ms: number, signal: AbortSignal) => Promise<void>;
}

/**
 * Giữ kết nối cho tới khi `signal` bị hủy.
 *
 * Không dùng `withAutomaticReconnect` của SignalR: nó không thử lại khi lần kết nối đầu tiên thất bại,
 * mặc định bỏ cuộc sau 4 lần, và vẫn cần code riêng để vào lại group. Ở đây kết nối lại chỉ là làm lại
 * từ đầu, nên chỉ có một luồng phải đúng.
 */
export async function keepConnected({ connect, onStatus, signal, wait = sleep }: KeepConnectedOptions): Promise<void> {
  let failures = 0;

  while (!signal.aborted) {
    try {
      const connection = await connect();
      if (!connection || signal.aborted) return;

      failures = 0;
      onStatus(true);
      await connection.closed;
    } catch {
      // Mất mạng hoặc server đang khởi động lại: thử lại bên dưới.
    }
    if (signal.aborted) return;

    onStatus(false);
    await wait(retryDelay(failures++), signal);
  }
}

/** 1s, 2s, 4s… tối đa 15s. Nhân ngẫu nhiên để mọi client không cùng ập vào khi server vừa sống lại. */
export function retryDelay(failures: number, random = Math.random()): number {
  return Math.min(MAX_DELAY_MS, 1000 * 2 ** failures) * (0.5 + random / 2);
}

function sleep(ms: number, signal: AbortSignal): Promise<void> {
  return new Promise((resolve) => {
    const finish = () => {
      clearTimeout(timer);
      signal.removeEventListener("abort", finish);
      resolve();
    };
    const timer = setTimeout(finish, ms);
    signal.addEventListener("abort", finish);
  });
}

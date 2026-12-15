/**
 * Gộp các lần gọi dồn dập: đang chạy mà có thêm lời gọi thì chỉ chạy lại đúng một lần sau khi xong.
 *
 * Vẫn phải chạy lại, vì lần đang chạy có thể đã đọc dữ liệu từ trước khi thay đổi mới xảy ra.
 */
export function coalesce(run: () => Promise<unknown>): () => void {
  let running = false;
  let again = false;

  async function loop() {
    running = true;
    try {
      do {
        again = false;
        // Lỗi là việc của `run`. Ở đây chỉ cần không bị kẹt ở trạng thái đang chạy.
        await run().catch(() => {});
      } while (again);
    } finally {
      running = false;
    }
  }

  return () => {
    if (running) again = true;
    else void loop();
  };
}

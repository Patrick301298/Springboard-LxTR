/**
 * Gộp các lần gọi cùng key: ai đến khi đang có lần gọi dở thì chờ chung, ai đến trong
 * `graceMs` sau khi xong thì nhận lại kết quả cũ. Lần gọi thất bại không được giữ lại.
 *
 * Chỉ có tác dụng trong một process.
 */
export function singleFlight<T>(run: (key: string) => Promise<T>, graceMs: number): (key: string) => Promise<T> {
  const calls = new Map<string, Promise<T>>();

  return (key) => {
    const existing = calls.get(key);
    if (existing) return existing;

    const call = run(key);
    calls.set(key, call);
    call.then(
      () => setTimeout(() => calls.delete(key), graceMs).unref(),
      () => calls.delete(key),
    );
    return call;
  };
}

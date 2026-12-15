/** Báo khi mất kết nối realtime. Khung luôn có trong trang để trình đọc màn hình đọc khi nội dung đổi. */
export function ConnectionStatus({ offline }: { offline: boolean }) {
  return (
    <div role="status" className="pointer-events-none fixed inset-x-0 bottom-4 z-10 flex justify-center px-4">
      {offline && (
        <p className="rounded-full bg-surface px-4 py-2 text-sm text-muted shadow-lg">
          Mất kết nối, đang thử lại. Thay đổi của người khác có thể chưa hiện.
        </p>
      )}
    </div>
  );
}

import { ErrorText } from "@/components/error-text";

/** Lỗi đặt trên nền màu của board: cần lớp nền riêng, vì chữ đỏ trên nền màu không đọc được. */
export function BoardError({ error }: { error: Error | null }) {
  if (!error) return null;

  return (
    <div className="mb-4 self-start rounded-lg bg-surface px-4 py-2.5 shadow-sm">
      <ErrorText error={error} />
    </div>
  );
}

import Link from "next/link";

export function BoardNotFound() {
  return (
    <div className="flex flex-1 flex-col items-center justify-center gap-4 p-6 text-center">
      <h1 className="text-2xl font-bold">Không tìm thấy board</h1>
      <p className="text-muted">Board không tồn tại, hoặc bạn không phải thành viên.</p>
      <Link href="/boards" className="font-semibold text-primary hover:underline">
        Về danh sách board
      </Link>
    </div>
  );
}

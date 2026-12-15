import Link from "next/link";

export default function BoardNotFound() {
  return (
    <div className="flex flex-1 flex-col items-center justify-center gap-4 p-6 text-center">
      <h1 className="text-xl font-semibold">Không tìm thấy board</h1>
      <p className="text-sm opacity-70">Board không tồn tại, hoặc bạn không phải thành viên.</p>
      <Link href="/boards" className="font-medium underline">
        Về danh sách board
      </Link>
    </div>
  );
}

"use client";

export default function ErrorPage() {
  return (
    <main className="flex flex-1 flex-col items-center justify-center gap-4 p-6 text-center">
      <h1 className="text-xl font-semibold">Có lỗi xảy ra</h1>
      <p className="text-sm opacity-70">Không tải được dữ liệu, có thể máy chủ đang tạm ngưng.</p>
      <button
        type="button"
        onClick={() => window.location.reload()}
        className="rounded-md border border-current/20 px-4 py-2 text-sm font-medium hover:bg-current/5"
      >
        Tải lại trang
      </button>
    </main>
  );
}

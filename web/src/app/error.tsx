"use client";

import { Button } from "@/components/button";

export default function ErrorPage() {
  return (
    <main className="flex flex-1 flex-col items-center justify-center gap-4 p-6 text-center">
      <h1 className="text-2xl font-bold">Có lỗi xảy ra</h1>
      <p className="text-muted">Không tải được dữ liệu, có thể máy chủ đang tạm ngưng.</p>
      <Button onClick={() => window.location.reload()}>Tải lại trang</Button>
    </main>
  );
}

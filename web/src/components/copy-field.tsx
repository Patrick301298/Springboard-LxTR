"use client";

import { useRef, useState } from "react";
import { Button } from "@/components/button";

/** Ô chỉ đọc kèm nút sao chép. */
export function CopyField({ label, value }: { label: string; value: string }) {
  const inputRef = useRef<HTMLInputElement>(null);
  const [result, setResult] = useState<"copied" | "failed" | null>(null);

  async function handleCopy() {
    try {
      await navigator.clipboard.writeText(value);
      setResult("copied");
    } catch {
      // Trình duyệt chặn clipboard, hoặc trang không chạy qua HTTPS: bôi đen sẵn để người dùng tự copy.
      inputRef.current?.select();
      setResult("failed");
    }
  }

  return (
    <div className="flex flex-col gap-1">
      <div className="flex gap-2">
        <input
          ref={inputRef}
          readOnly
          value={value}
          aria-label={label}
          onFocus={(event) => event.target.select()}
          className="field min-w-0 flex-1 text-sm"
        />
        <Button variant="primary" onClick={handleCopy}>
          {result === "copied" ? "Đã sao chép" : "Sao chép"}
        </Button>
      </div>
      {/* Luôn có trong trang để trình đọc màn hình đọc khi nội dung đổi. */}
      <p role="status" className={result === "failed" ? "text-sm text-muted" : "sr-only"}>
        {result === "copied" && "Đã sao chép link."}
        {result === "failed" && "Không tự sao chép được. Link đã được bôi đen, hãy bấm Ctrl+C."}
      </p>
    </div>
  );
}

import type { CSSProperties } from "react";

/** Đều đủ đậm để chữ trắng đọc rõ (tương phản từ 4.5:1). */
const COLORS = ["#2f5fe0", "#0b7685", "#b03a78", "#6a4fc9", "#237a52", "#1470ad", "#50607f"];

/** Cùng id luôn ra cùng màu, nên không phải lưu màu trong DB. Lấy đuôi vì đầu UUID v7 là thời gian. */
export function colorOf(id: string): string {
  return COLORS[parseInt(id.slice(-6), 16) % COLORS.length];
}

/** Đặt biến CSS `--board`, dùng cho class `board-ground` và `bg-(--board)`. */
export const boardColorStyle = (boardId: string) => ({ "--board": colorOf(boardId) }) as CSSProperties;

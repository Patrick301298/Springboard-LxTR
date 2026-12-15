import { boardColorStyle } from "@/lib/board-color";

/** Hình thu nhỏ của board: vài cột với số card khác nhau. Chỉ để phân biệt, không phải dữ liệu thật. */
export function BoardCover({ boardId }: { boardId: string }) {
  // Lấy từ id nên mỗi board một kiểu, và lần nào vẽ cũng giống nhau.
  const columns = [...boardId.slice(-12, -8)].map((digit) => (parseInt(digit, 16) % 3) + 1);

  return (
    <div
      aria-hidden
      style={boardColorStyle(boardId)}
      className="flex h-32 bg-(--board) gap-2.5 overflow-hidden px-5 pt-5"
    >
      {columns.map((cards, column) => (
        <div key={column} className="flex flex-1 flex-col gap-1.5 rounded-t-lg bg-white/20 p-2">
          {Array.from({ length: cards }, (_, card) => (
            <div key={card} className={`h-5 rounded ${column === 1 && card === 0 ? "bg-note" : "bg-white/85"}`} />
          ))}
        </div>
      ))}
    </div>
  );
}

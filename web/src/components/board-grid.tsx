import Link from "next/link";
import { BoardCover } from "@/components/board-cover";
import { LogoMark } from "@/components/logo";
import { ROLE_LABELS } from "@/lib/role-labels";
import type { Board } from "@/types/board";

export function BoardGrid({ boards }: { boards: Board[] }) {
  if (boards.length === 0) {
    return (
      <div className="flex flex-col items-center gap-2 rounded-xl border-2 border-dashed border-line px-6 py-16 text-center">
        <LogoMark className="mb-3 size-16" />
        <p className="text-lg font-semibold">Bạn chưa có board nào</p>
        <p className="text-muted">Đặt tên ở ô phía trên để tạo board đầu tiên.</p>
      </div>
    );
  }

  return (
    <ul className="grid gap-5 sm:grid-cols-2 lg:grid-cols-3">
      {boards.map((board) => (
        <li key={board.id}>
          <Link
            href={`/boards/${board.id}`}
            className="flex h-full flex-col overflow-hidden rounded-xl border border-line bg-surface transition hover:shadow-lg motion-safe:hover:-translate-y-1"
          >
            <BoardCover boardId={board.id} />
            <span className="flex flex-1 items-start justify-between gap-3 p-4">
              <span className="line-clamp-2 font-semibold wrap-anywhere">{board.name}</span>
              <span className="shrink-0 text-sm text-muted">{ROLE_LABELS[board.role]}</span>
            </span>
          </Link>
        </li>
      ))}
    </ul>
  );
}

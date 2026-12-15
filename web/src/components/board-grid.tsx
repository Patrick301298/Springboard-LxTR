import Link from "next/link";
import type { Board, BoardRole } from "@/types/board";

const ROLE_LABELS: Record<BoardRole, string> = {
  owner: "Chủ board",
  editor: "Được sửa",
  viewer: "Chỉ xem",
};

export function BoardGrid({ boards }: { boards: Board[] }) {
  if (boards.length === 0) {
    return <p className="opacity-70">Bạn chưa có board nào. Hãy tạo board đầu tiên ở trên.</p>;
  }

  return (
    <ul className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
      {boards.map((board) => (
        <li key={board.id}>
          <Link
            href={`/boards/${board.id}`}
            className="flex h-28 flex-col justify-between rounded-lg border border-current/15 p-4 hover:bg-current/5"
          >
            <span className="line-clamp-2 font-medium wrap-anywhere">{board.name}</span>
            <span className="text-sm opacity-70">{ROLE_LABELS[board.role]}</span>
          </Link>
        </li>
      ))}
    </ul>
  );
}

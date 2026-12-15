import type { BoardDetails } from "@/types/board";
import { ListColumn } from "@/components/list-column";

export function BoardView({ board }: { board: BoardDetails }) {
  return (
    <>
      <h1 className="mb-4 text-2xl font-semibold wrap-anywhere">{board.name}</h1>
      {board.lists.length === 0 ? (
        <p className="opacity-70">Board này chưa có list nào.</p>
      ) : (
        <div className="flex flex-1 items-start gap-4 overflow-x-auto pb-4">
          {board.lists.map((list) => (
            <ListColumn key={list.id} list={list} />
          ))}
        </div>
      )}
    </>
  );
}

"use client";

import { useQuery } from "@tanstack/react-query";
import { AddList } from "@/components/add-list";
import { BoardHeader } from "@/components/board-header";
import { BoardNotFound } from "@/components/board-not-found";
import { ErrorText } from "@/components/error-text";
import { ListColumn } from "@/components/list-column";
import { ApiError } from "@/lib/api-client";
import { boardQuery } from "@/lib/board-query";

export function BoardView({ boardId }: { boardId: string }) {
  // Trang đã nạp sẵn dữ liệu vào cache, nên lần render đầu (kể cả trên server) đã có board.
  const { data: board, error } = useQuery(boardQuery(boardId));

  // Board vừa bị xóa, hoặc mình vừa bị gỡ khỏi board: cache vẫn còn dữ liệu cũ nhưng không được hiện nữa.
  if (error instanceof ApiError && error.status === 404) return <BoardNotFound />;
  if (!board) return <ErrorText error={error} />;

  // Chỉ để ẩn nút. API mới là nơi chặn thật.
  const canEdit = board.role !== "viewer";

  return (
    <>
      <BoardHeader board={board} />
      <ErrorText error={error} />
      {board.lists.length === 0 && !canEdit && <p className="opacity-70">Board này chưa có list nào.</p>}
      <div className="flex flex-1 items-start gap-4 overflow-x-auto pb-4">
        {board.lists.map((list) => (
          <ListColumn key={list.id} boardId={boardId} list={list} canEdit={canEdit} />
        ))}
        {canEdit && <AddList boardId={boardId} />}
      </div>
    </>
  );
}

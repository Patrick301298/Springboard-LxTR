"use client";

import { useQuery } from "@tanstack/react-query";
import { BoardCanvas } from "@/components/board-canvas";
import { BoardError } from "@/components/board-error";
import { BoardHeader } from "@/components/board-header";
import { BoardNotFound } from "@/components/board-not-found";
import { ConnectionStatus } from "@/components/connection-status";
import { ErrorText } from "@/components/error-text";
import { useBoardRealtime } from "@/hooks/use-board-realtime";
import { ApiError } from "@/lib/api-client";
import { boardColorStyle } from "@/lib/board-color";
import { boardQuery } from "@/lib/board-query";

export function BoardView({ boardId }: { boardId: string }) {
  // Trang đã nạp sẵn dữ liệu vào cache, nên lần render đầu (kể cả trên server) đã có board.
  const { data: board, error } = useQuery(boardQuery(boardId));
  const { offline, viewers } = useBoardRealtime(boardId);

  // Board vừa bị xóa, hoặc mình vừa bị gỡ khỏi board: cache vẫn còn dữ liệu cũ nhưng không được hiện nữa.
  if (error instanceof ApiError && error.status === 404) return <BoardNotFound />;
  if (!board) return <ErrorText error={error} />;

  // Chỉ để ẩn nút. API mới là nơi chặn thật.
  const canEdit = board.role !== "viewer";

  return (
    <div style={boardColorStyle(boardId)} className="board-ground flex flex-1 flex-col p-4 sm:p-6">
      <BoardHeader board={board} viewers={viewers} />
      <BoardError error={error} />
      {board.lists.length === 0 && !canEdit && <p>Board này chưa có list nào.</p>}
      <BoardCanvas boardId={boardId} lists={board.lists} labels={board.labels} canEdit={canEdit} />
      <ConnectionStatus offline={offline} />
    </div>
  );
}

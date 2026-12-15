import "server-only";
import type { Board, BoardDetails } from "@/types/board";
import { getAsUser } from "./session";

export async function getBoards(): Promise<Board[]> {
  return (await getAsUser<Board[]>("/boards")) ?? [];
}

/** `null` nếu board không tồn tại hoặc người dùng không phải thành viên. */
export function getBoard(boardId: string): Promise<BoardDetails | null> {
  return getAsUser<BoardDetails>(`/boards/${encodeURIComponent(boardId)}`);
}

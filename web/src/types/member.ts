import type { BoardRole } from "./board";

export interface Member {
  userId: string;
  email: string;
  displayName: string;
  role: BoardRole;
}

/** Owner là người tạo board, không cấp cho người khác được. */
export type AssignableRole = Exclude<BoardRole, "owner">;

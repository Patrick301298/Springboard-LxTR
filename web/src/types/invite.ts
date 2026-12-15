import type { AssignableRole } from "./member";

export interface Invite {
  token: string;
  role: AssignableRole;
  /** Thời điểm dạng ISO 8601. */
  expiresAt: string;
}

/** Những gì người cầm link được thấy trước khi tham gia. */
export interface InvitePreview {
  boardName: string;
  ownerName: string;
  role: AssignableRole;
  /** Chỉ có khi người xem đã là thành viên. */
  joinedBoardId: string | null;
}

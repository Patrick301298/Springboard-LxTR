export type BoardRole = "viewer" | "editor" | "owner";

export interface Board {
  id: string;
  name: string;
  /** Role của người đang đăng nhập trên board này. */
  role: BoardRole;
  createdAt: string;
}

/** Board kèm toàn bộ list và card, đã sắp theo position. */
export interface BoardDetails extends Board {
  labels: Label[];
  lists: BoardList[];
}

export interface BoardList {
  id: string;
  name: string;
  position: string;
  cards: Card[];
}

export interface Card {
  id: string;
  listId: string;
  title: string;
  description: string | null;
  position: string;
  /** Dạng "YYYY-MM-DD". */
  dueDate: string | null;
  /** Tăng mỗi lần sửa tiêu đề, mô tả hoặc hạn. Gửi lại khi sửa để server phát hiện xung đột. */
  version: number;
  assignees: Assignee[];
  /** Tên và màu nằm ở `labels` của board. */
  labelIds: string[];
}

export interface Assignee {
  userId: string;
  displayName: string;
}

export type LabelColor = "gray" | "red" | "orange" | "yellow" | "green" | "blue" | "purple" | "pink";

export interface Label {
  id: string;
  name: string;
  color: LabelColor;
}

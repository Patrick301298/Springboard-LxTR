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
}

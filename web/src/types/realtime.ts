/** Cách mở kết nối tới SignalR hub. */
export interface RealtimeTicket {
  url: string;
  /** Sống khoảng một phút, nên lấy ngay trước mỗi lần kết nối. */
  token: string;
}

export interface BoardChangedMessage {
  boardId: string;
  clientMutationId: string | null;
}

/** Một người đang mở board. */
export interface BoardViewer {
  userId: string;
  displayName: string;
}

export interface PresenceChangedMessage {
  boardId: string;
  /** Luôn tăng trong một kết nối. Tin có số nhỏ hơn tin đã nhận là tin cũ tới muộn. */
  revision: number;
  viewers: BoardViewer[];
}

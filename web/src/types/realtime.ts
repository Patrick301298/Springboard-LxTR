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

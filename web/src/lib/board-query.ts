import { queryOptions } from "@tanstack/react-query";
import type { BoardDetails } from "@/types/board";
import { requestApi } from "./api-client";

/** Dùng chung cho server (nạp sẵn dữ liệu) và trình duyệt (tải lại). `queryFn` chỉ chạy ở trình duyệt. */
export const boardQuery = (boardId: string) =>
  queryOptions({
    queryKey: ["board", boardId],
    queryFn: () => requestApi<BoardDetails>("GET", `/api/boards/${boardId}`),
  });

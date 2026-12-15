import { useMutation, useQueryClient } from "@tanstack/react-query";
import { requestApi } from "@/lib/api-client";
import { boardQuery } from "@/lib/board-query";
import type { BoardList, Card } from "@/types/board";

/**
 * Nền chung cho các thay đổi trên board: gọi API xong thì tải lại cả board. Riêng kéo card là
 * optimistic, xem `useMoveCard`.
 *
 * Tải lại cả khi lỗi, vì lỗi thường nghĩa là dữ liệu đang hiện đã cũ (ví dụ card vừa bị người khác
 * xóa). `onSettled` trả về promise nên `isPending` kéo dài tới khi giao diện có dữ liệu mới.
 */
export function useBoardMutation<TVariables, TData>(boardId: string, mutationFn: (variables: TVariables) => Promise<TData>) {
  const queryClient = useQueryClient();

  return useMutation<TData, Error, TVariables>({
    mutationFn,
    onSettled: () => queryClient.invalidateQueries(boardQuery(boardId)),
  });
}

export const useRenameBoard = (boardId: string) =>
  useBoardMutation(boardId, (name: string) => requestApi<void>("PATCH", `/api/boards/${boardId}`, { name }));

export const useCreateList = (boardId: string) =>
  useBoardMutation(boardId, (name: string) => requestApi<BoardList>("POST", `/api/boards/${boardId}/lists`, { name }));

export const useRenameList = (boardId: string, listId: string) =>
  useBoardMutation(boardId, (name: string) =>
    requestApi<void>("PATCH", `/api/boards/${boardId}/lists/${listId}`, { name }),
  );

export const useDeleteList = (boardId: string, listId: string) =>
  useBoardMutation<void, void>(boardId, () => requestApi("DELETE", `/api/boards/${boardId}/lists/${listId}`));

export const useCreateCard = (boardId: string, listId: string) =>
  useBoardMutation(boardId, (title: string) =>
    requestApi<Card>("POST", `/api/boards/${boardId}/lists/${listId}/cards`, { title }),
  );

/** API thay toàn bộ nội dung card, nên luôn phải gửi đủ. `version` là của bản card lúc bắt đầu sửa. */
export type CardContent = Pick<Card, "title" | "description" | "dueDate" | "version">;

export const useUpdateCard = (boardId: string, cardId: string) =>
  useBoardMutation(boardId, (content: CardContent) =>
    requestApi<void>("PUT", `/api/boards/${boardId}/cards/${cardId}`, content),
  );

export interface CardLink {
  type: "assignees" | "labels";
  id: string;
}

/** Gắn (`true`) hoặc gỡ (`false`) một người hay một label. */
export const useCardLink = (boardId: string, cardId: string, { type, id }: CardLink) =>
  useBoardMutation(boardId, (linked: boolean) => {
    const url = `/api/boards/${boardId}/cards/${cardId}/${type}/${id}`;
    // Body rỗng vì route handler chỉ nhận PUT dạng JSON.
    return linked ? requestApi<void>("PUT", url, {}) : requestApi<void>("DELETE", url);
  });

export const useDeleteCard = (boardId: string, cardId: string) =>
  useBoardMutation<void, void>(boardId, () => requestApi("DELETE", `/api/boards/${boardId}/cards/${cardId}`));

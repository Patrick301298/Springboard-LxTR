import { useMutation, useQueryClient } from "@tanstack/react-query";
import { requestApi } from "@/lib/api-client";
import { boardQuery } from "@/lib/board-query";
import type { CardMove } from "@/lib/move-card";
import type { BoardList, Card } from "@/types/board";

/**
 * Nền chung cho mọi thay đổi trên board: gọi API xong thì tải lại cả board.
 *
 * Tải lại cả khi lỗi, vì lỗi thường nghĩa là dữ liệu đang hiện đã cũ (ví dụ card vừa bị người khác
 * xóa). `onSettled` trả về promise nên `isPending` kéo dài tới khi giao diện có dữ liệu mới.
 */
function useBoardMutation<TVariables, TData>(boardId: string, mutationFn: (variables: TVariables) => Promise<TData>) {
  const queryClient = useQueryClient();

  return useMutation<TData, Error, TVariables>({
    mutationFn,
    onSettled: () => queryClient.invalidateQueries(boardQuery(boardId)),
  });
}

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

/** API thay toàn bộ nội dung card, nên luôn phải gửi đủ cả hai. */
export type CardContent = Pick<Card, "title" | "description">;

export const useUpdateCard = (boardId: string, cardId: string) =>
  useBoardMutation(boardId, (content: CardContent) =>
    requestApi<void>("PUT", `/api/boards/${boardId}/cards/${cardId}`, content),
  );

/** Không gửi position: server tự tính, vì board đang hiện có thể đã cũ. */
export const useMoveCard = (boardId: string) =>
  useBoardMutation(boardId, ({ cardId, listId, previousCardId }: CardMove) =>
    requestApi<Card>("POST", `/api/boards/${boardId}/cards/${cardId}/move`, { listId, previousCardId }),
  );

export const useDeleteCard = (boardId: string, cardId: string) =>
  useBoardMutation<void, void>(boardId, () => requestApi("DELETE", `/api/boards/${boardId}/cards/${cardId}`));

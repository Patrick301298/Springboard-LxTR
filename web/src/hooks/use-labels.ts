import { useBoardMutation } from "@/hooks/use-board-mutation";
import { requestApi } from "@/lib/api-client";
import type { Label } from "@/types/board";

export type LabelContent = Pick<Label, "name" | "color">;

/** Tạo label rồi gắn luôn vào card đang mở. */
export const useCreateLabel = (boardId: string, cardId: string) =>
  useBoardMutation(boardId, async (content: LabelContent) => {
    const label = await requestApi<Label>("POST", `/api/boards/${boardId}/labels`, content);
    await requestApi<void>("PUT", `/api/boards/${boardId}/cards/${cardId}/labels/${label.id}`, {});
  });

export const useUpdateLabel = (boardId: string, labelId: string) =>
  useBoardMutation(boardId, (content: LabelContent) =>
    requestApi<void>("PUT", `/api/boards/${boardId}/labels/${labelId}`, content),
  );

export const useDeleteLabel = (boardId: string, labelId: string) =>
  useBoardMutation<void, void>(boardId, () => requestApi("DELETE", `/api/boards/${boardId}/labels/${labelId}`));

import { notifyManager, useMutation, useQueryClient } from "@tanstack/react-query";
import { useMemo, useState } from "react";
import { requestApi } from "@/lib/api-client";
import { boardQuery } from "@/lib/board-query";
import { moveCard, type CardMove } from "@/lib/move-card";
import type { BoardList, Card } from "@/types/board";

/**
 * Optimistic UI cho việc kéo card: board hiển thị = dữ liệu server + các lần kéo đang chờ.
 *
 * Không ghi thẳng vào cache rồi khôi phục bản chụp cũ khi lỗi: nếu lần kéo 1 lỗi trong lúc lần kéo 2
 * đang chờ, bản chụp trước lần 1 sẽ xóa luôn lần 2. Ở đây rollback chỉ là bỏ lần kéo lỗi khỏi
 * danh sách chờ.
 */
export function useMoveCard(boardId: string, serverLists: BoardList[]) {
  const queryClient = useQueryClient();
  const { queryKey } = boardQuery(boardId);
  const [pending, setPending] = useState<CardMove[]>([]);
  const [error, setError] = useState<Error | null>(null);

  const lists = useMemo(() => pending.reduce(moveCard, serverLists), [pending, serverLists]);

  const settle = (move: CardMove) => setPending((moves) => moves.filter((item) => item !== move));

  const mutationKey = ["move-card", boardId];
  const { mutateAsync } = useMutation({
    mutationKey,
    // Cùng scope thì gửi lần lượt. Lần kéo sau có thể lấy card của lần trước làm mốc, gửi song song
    // mà tới nơi sai thứ tự thì server trả 409.
    scope: { id: mutationKey.join(":") },
    // Mất mạng thì báo lỗi ngay. Mặc định là chờ có mạng lại, trong lúc đó card trông như đã lưu.
    networkMode: "always",
    // Không gửi position: server tự tính, vì board đang hiện có thể đã cũ.
    mutationFn: ({ cardId, listId, previousCardId }: CardMove) =>
      requestApi<Card>("POST", `/api/boards/${boardId}/cards/${cardId}/move`, { listId, previousCardId }),
    onSuccess: async (_, move) => {
      // Một lần tải lại bắt đầu từ trước có thể mang dữ liệu cũ về đè lên kết quả này.
      await queryClient.cancelQueries({ queryKey });
      queryClient.setQueryData(queryKey, (board) => board && { ...board, lists: moveCard(board.lists, move) });
    },
    onError: (moveError, move) => {
      // Rollback ngay, không chờ tải lại board xong.
      setError(moveError);
      settle(move);
    },
    // Kéo liên tiếp thì chỉ tải lại một lần ở cuối. Vẫn cần tải lại, vì server có thể đã rebalance
    // hoặc có thay đổi của người khác.
    onSettled: () =>
      queryClient.isMutating({ mutationKey }) === 1 ? queryClient.invalidateQueries({ queryKey }) : undefined,
  });

  function move(cardMove: CardMove) {
    setError(null);
    setPending((moves) => [...moves, cardMove]);
    mutateAsync(cardMove).then(
      // TanStack Query báo cache thay đổi trễ một nhịp. Xếp hàng sau nó, nếu không sẽ có một khung hình
      // card đã hết chờ mà cache vẫn cũ, làm card nháy về chỗ cũ.
      () => notifyManager.schedule(() => settle(cardMove)),
      () => {}, // onError đã xử lý.
    );
  }

  return { lists, move, error };
}

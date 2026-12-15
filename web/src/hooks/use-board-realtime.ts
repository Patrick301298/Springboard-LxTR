import { useQueryClient } from "@tanstack/react-query";
import { useEffect, useState } from "react";
import { openBoardConnection } from "@/lib/board-connection";
import { boardQuery } from "@/lib/board-query";
import { coalesce } from "@/lib/coalesce";
import { keepConnected } from "@/lib/keep-connected";
import { membersQuery } from "@/lib/members-query";
import { isOwnMutation } from "@/lib/mutation-id";

/**
 * Tải lại board mỗi khi người khác thay đổi nó.
 *
 * @returns `true` khi đang mất kết nối, tức là board có thể đã cũ.
 */
export function useBoardRealtime(boardId: string): boolean {
  const queryClient = useQueryClient();
  const [offline, setOffline] = useState(false);

  useEffect(() => {
    const controller = new AbortController();
    const { signal } = controller;

    const refetch = coalesce(() =>
      Promise.all([
        queryClient.invalidateQueries(boardQuery(boardId)),
        queryClient.invalidateQueries(membersQuery(boardId)),
      ]),
    );

    void keepConnected({
      signal,
      onStatus: (online) => setOffline(!online),
      async connect() {
        const connection = await openBoardConnection({
          boardId,
          signal,
          onChanged: ({ clientMutationId }) => {
            // Mutation của chính tab này tự cập nhật cache. Tải lại thêm lần nữa vừa thừa vừa có thể
            // làm card đang chờ lưu bị giật.
            if (!isOwnMutation(clientMutationId)) refetch();
          },
        });
        // Sau khi vào group mới tải lại, để không sót thay đổi xảy ra lúc chưa kết nối. Bị từ chối cũng
        // tải lại: API sẽ trả 404 hoặc 401 và giao diện đã biết xử lý hai lỗi đó.
        if (!signal.aborted) refetch();
        return connection;
      },
    });

    return () => controller.abort();
  }, [boardId, queryClient]);

  return offline;
}

import { useQueryClient } from "@tanstack/react-query";
import { useEffect, useState } from "react";
import { activitiesQuery } from "@/lib/activities-query";
import { openBoardConnection } from "@/lib/board-connection";
import { boardQuery } from "@/lib/board-query";
import { coalesce } from "@/lib/coalesce";
import { keepConnected } from "@/lib/keep-connected";
import { membersQuery } from "@/lib/members-query";
import { isOwnMutation } from "@/lib/mutation-id";
import type { BoardViewer } from "@/types/realtime";

interface BoardRealtime {
  /** Đang mất kết nối, tức là board có thể đã cũ. */
  offline: boolean;
  /** Những người đang mở board, gồm cả mình. Rỗng khi chưa kết nối. */
  viewers: BoardViewer[];
}

/** Tải lại board mỗi khi người khác thay đổi nó, và cho biết ai đang cùng xem. */
export function useBoardRealtime(boardId: string): BoardRealtime {
  const queryClient = useQueryClient();
  const [offline, setOffline] = useState(false);
  const [viewers, setViewers] = useState<BoardViewer[]>([]);

  useEffect(() => {
    const controller = new AbortController();
    const { signal } = controller;

    const refetch = coalesce(() =>
      Promise.all([
        queryClient.invalidateQueries(boardQuery(boardId)),
        queryClient.invalidateQueries(membersQuery(boardId)),
        queryClient.invalidateQueries({ queryKey: activitiesQuery(boardId).queryKey }),
      ]),
    );

    void keepConnected({
      signal,
      onStatus: (online) => {
        setOffline(!online);
        // Mất kết nối thì không còn biết ai đang xem.
        if (!online) setViewers([]);
      },
      async connect() {
        const connection = await openBoardConnection({
          boardId,
          signal,
          onViewers: setViewers,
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

  return { offline, viewers };
}

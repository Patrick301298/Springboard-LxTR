import { infiniteQueryOptions } from "@tanstack/react-query";
import type { ActivityPage } from "@/types/activity";
import { requestApi } from "./api-client";

export const activitiesQuery = (boardId: string) =>
  infiniteQueryOptions({
    queryKey: ["activities", boardId],
    queryFn: ({ pageParam }) =>
      requestApi<ActivityPage>(
        "GET",
        `/api/boards/${boardId}/activities${pageParam === null ? "" : `?before=${pageParam}`}`,
      ),
    initialPageParam: null as number | null,
    getNextPageParam: ({ items, hasMore }) => (hasMore ? items.at(-1)?.id : undefined),
    // Mở lại hộp thoại thì luôn tải lại: thao tác của chính mình không làm mới query này.
    staleTime: 0,
  });

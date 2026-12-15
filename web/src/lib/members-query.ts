import { queryOptions } from "@tanstack/react-query";
import type { Member } from "@/types/member";
import { requestApi } from "./api-client";

export const membersQuery = (boardId: string) =>
  queryOptions({
    queryKey: ["members", boardId],
    queryFn: () => requestApi<Member[]>("GET", `/api/boards/${boardId}/members`),
  });

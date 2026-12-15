import { queryOptions, useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { requestApi } from "@/lib/api-client";
import type { Invite } from "@/types/invite";
import type { AssignableRole } from "@/types/member";

const inviteQuery = (boardId: string) =>
  queryOptions({
    queryKey: ["invite", boardId],
    // API trả 204 khi chưa có link. TanStack Query không nhận undefined nên đổi thành null.
    queryFn: async () => (await requestApi<Invite | undefined>("GET", `/api/boards/${boardId}/invite`)) ?? null,
  });

export const useInvite = (boardId: string) => useQuery(inviteQuery(boardId));

/** Tạo link mới. Link cũ, nếu có, hết hiệu lực ngay. */
export function useCreateInvite(boardId: string) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (role: AssignableRole) => requestApi<Invite>("POST", `/api/boards/${boardId}/invite`, { role }),
    onSuccess: (invite) => queryClient.setQueryData(inviteQuery(boardId).queryKey, invite),
  });
}

export function useDeleteInvite(boardId: string) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: () => requestApi<void>("DELETE", `/api/boards/${boardId}/invite`),
    onSuccess: () => queryClient.setQueryData(inviteQuery(boardId).queryKey, null),
  });
}

import { queryOptions, useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { requestApi } from "@/lib/api-client";
import { boardQuery } from "@/lib/board-query";
import type { AssignableRole, Member } from "@/types/member";

const membersQuery = (boardId: string) =>
  queryOptions({
    queryKey: ["members", boardId],
    queryFn: () => requestApi<Member[]>("GET", `/api/boards/${boardId}/members`),
  });

export const useMembers = (boardId: string) => useQuery(membersQuery(boardId));

function useMemberMutation<TVariables, TData>(boardId: string, mutationFn: (variables: TVariables) => Promise<TData>) {
  const queryClient = useQueryClient();

  return useMutation<TData, Error, TVariables>({
    mutationFn,
    onSettled: () =>
      Promise.all([
        queryClient.invalidateQueries(membersQuery(boardId)),
        // Xóa thành viên thì API cũng gỡ họ khỏi các card.
        queryClient.invalidateQueries(boardQuery(boardId)),
      ]),
  });
}

export const useAddMember = (boardId: string) =>
  useMemberMutation(boardId, (invite: { email: string; role: AssignableRole }) =>
    requestApi<Member>("POST", `/api/boards/${boardId}/members`, invite),
  );

export const useChangeMemberRole = (boardId: string, userId: string) =>
  useMemberMutation(boardId, (role: AssignableRole) =>
    requestApi<void>("PATCH", `/api/boards/${boardId}/members/${userId}`, { role }),
  );

export const useRemoveMember = (boardId: string, userId: string) =>
  useMemberMutation<void, void>(boardId, () => requestApi("DELETE", `/api/boards/${boardId}/members/${userId}`));

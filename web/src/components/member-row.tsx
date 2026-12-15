"use client";

import { ErrorText } from "@/components/error-text";
import { RoleSelect } from "@/components/role-select";
import { useChangeMemberRole, useRemoveMember } from "@/hooks/use-members";
import { ROLE_LABELS } from "@/lib/role-labels";
import type { Member } from "@/types/member";

interface MemberRowProps {
  boardId: string;
  member: Member;
  canManage: boolean;
}

export function MemberRow({ boardId, member, canManage }: MemberRowProps) {
  const changeRole = useChangeMemberRole(boardId, member.userId);
  const removeMember = useRemoveMember(boardId, member.userId);
  const pending = changeRole.isPending || removeMember.isPending;

  function handleRemove() {
    if (window.confirm(`Xóa ${member.displayName} khỏi board?`)) removeMember.mutate();
  }

  return (
    <li className="py-2">
      <div className="flex items-center gap-3">
        <div className="mr-auto min-w-0">
          <p className="truncate text-sm font-medium">{member.displayName}</p>
          <p className="truncate text-sm opacity-70">{member.email}</p>
        </div>
        {canManage && member.role !== "owner" ? (
          <>
            <RoleSelect
              // Trong lúc lưu thì hiện role vừa chọn, không nhảy về role cũ.
              value={changeRole.isPending ? changeRole.variables : member.role}
              onValueChange={(role) => changeRole.mutate(role)}
              disabled={pending}
              aria-label={`Role của ${member.displayName}`}
            />
            <button
              type="button"
              onClick={handleRemove}
              disabled={pending}
              aria-label={`Xóa ${member.displayName} khỏi board`}
              className="text-sm text-red-600 hover:underline disabled:opacity-50 dark:text-red-400"
            >
              Xóa
            </button>
          </>
        ) : (
          <span className="shrink-0 text-sm opacity-70">{ROLE_LABELS[member.role]}</span>
        )}
      </div>
      <ErrorText error={changeRole.error ?? removeMember.error} />
    </li>
  );
}

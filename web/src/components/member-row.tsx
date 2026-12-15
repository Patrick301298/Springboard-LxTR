"use client";

import { useState } from "react";
import { Avatar } from "@/components/avatar";
import { ConfirmDelete } from "@/components/confirm-delete";
import { ErrorText } from "@/components/error-text";
import { IconButton } from "@/components/icon-button";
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
  const [confirming, setConfirming] = useState(false);
  const changeRole = useChangeMemberRole(boardId, member.userId);
  const removeMember = useRemoveMember(boardId, member.userId);

  return (
    <li className="py-3">
      <div className="flex items-center gap-3">
        <Avatar userId={member.userId} name={member.displayName} className="size-9 text-xs" />
        <div className="mr-auto min-w-0">
          <p className="truncate text-sm font-medium">{member.displayName}</p>
          <p className="truncate text-sm text-muted">{member.email}</p>
        </div>
        {canManage && member.role !== "owner" ? (
          <>
            <RoleSelect
              // Trong lúc lưu thì hiện role vừa chọn, không nhảy về role cũ.
              value={changeRole.isPending ? changeRole.variables : member.role}
              onValueChange={(role) => changeRole.mutate(role)}
              disabled={changeRole.isPending}
              aria-label={`Role của ${member.displayName}`}
            />
            <IconButton
              icon="trash"
              aria-label={`Xóa ${member.displayName} khỏi board`}
              onClick={() => setConfirming(true)}
              disabled={changeRole.isPending}
            />
          </>
        ) : (
          <span className="shrink-0 text-sm text-muted">{ROLE_LABELS[member.role]}</span>
        )}
      </div>
      <ErrorText error={changeRole.error} />
      {confirming && (
        <ConfirmDelete
          mutation={removeMember}
          title={`Xóa ${member.displayName} khỏi board?`}
          confirmLabel="Xóa thành viên"
          onClose={() => setConfirming(false)}
        >
          Người này không mở được board nữa và bị gỡ khỏi mọi card được giao. Nếu link mời
          còn bật, họ vẫn vào lại được bằng link đó.
        </ConfirmDelete>
      )}
    </li>
  );
}

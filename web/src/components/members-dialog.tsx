"use client";

import { AddMemberForm } from "@/components/add-member-form";
import { ErrorText } from "@/components/error-text";
import { IconButton } from "@/components/icon-button";
import { MemberRow } from "@/components/member-row";
import { Modal } from "@/components/modal";
import { useMembers } from "@/hooks/use-members";

interface MembersDialogProps {
  boardId: string;
  canManage: boolean;
  onClose: () => void;
}

export function MembersDialog({ boardId, canManage, onClose }: MembersDialogProps) {
  const { data: members, error, isPending } = useMembers(boardId);

  return (
    <Modal label="Thành viên" onClose={onClose}>
      <div className="flex flex-col gap-4">
        <div className="flex items-center justify-between">
          <h2 className="text-xl font-bold">Thành viên</h2>
          <IconButton icon="close" aria-label="Đóng" onClick={onClose} />
        </div>
        {canManage && <AddMemberForm boardId={boardId} />}
        {isPending && <p className="text-sm text-muted">Đang tải…</p>}
        <ErrorText error={error} />
        {members && (
          <ul className="divide-y divide-line">
            {members.map((member) => (
              <MemberRow key={member.userId} boardId={boardId} member={member} canManage={canManage} />
            ))}
          </ul>
        )}
      </div>
    </Modal>
  );
}

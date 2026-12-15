"use client";

import { AddMemberForm } from "@/components/add-member-form";
import { ErrorText } from "@/components/error-text";
import { IconButton } from "@/components/icon-button";
import { InviteLink } from "@/components/invite-link";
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
  const title = canManage ? "Chia sẻ board" : "Thành viên";

  return (
    <Modal label={title} onClose={onClose}>
      <div className="flex flex-col gap-5">
        <div className="flex items-center justify-between">
          <h2 className="text-xl font-bold">{title}</h2>
          <IconButton icon="close" aria-label="Đóng" onClick={onClose} />
        </div>
        {canManage && (
          <>
            <InviteLink boardId={boardId} />
            <section className="flex flex-col gap-2">
              <h3 className="text-sm font-semibold">Mời bằng email</h3>
              <AddMemberForm boardId={boardId} />
            </section>
          </>
        )}
        {isPending && <p className="text-sm text-muted">Đang tải…</p>}
        <ErrorText error={error} />
        {members && (
          <section>
            {canManage && <h3 className="text-sm font-semibold">Thành viên</h3>}
            <ul className="divide-y divide-line">
              {members.map((member) => (
                <MemberRow key={member.userId} boardId={boardId} member={member} canManage={canManage} />
              ))}
            </ul>
          </section>
        )}
      </div>
    </Modal>
  );
}

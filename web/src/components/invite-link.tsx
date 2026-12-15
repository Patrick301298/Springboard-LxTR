"use client";

import { useState } from "react";
import { Button } from "@/components/button";
import { CopyField } from "@/components/copy-field";
import { ErrorText } from "@/components/error-text";
import { RoleSelect } from "@/components/role-select";
import { useCreateInvite, useDeleteInvite, useInvite } from "@/hooks/use-invite";
import { formatDueDate, toDateString } from "@/lib/due-date";
import { ROLE_LABELS } from "@/lib/role-labels";
import type { AssignableRole } from "@/types/member";

/** Link để người khác tự vào board. Chỉ chủ board thấy phần này. */
export function InviteLink({ boardId }: { boardId: string }) {
  const { data: invite, error, isPending } = useInvite(boardId);
  const [role, setRole] = useState<AssignableRole>("editor");
  const createInvite = useCreateInvite(boardId);
  const deleteInvite = useDeleteInvite(boardId);
  const busy = createInvite.isPending || deleteInvite.isPending;

  return (
    <section className="flex flex-col gap-2">
      <h3 className="text-sm font-semibold">Link mời</h3>
      {isPending && <p className="text-sm text-muted">Đang tải…</p>}

      {invite && (
        <>
          {/* key: tạo link mới thì chữ "Đã sao chép" của link cũ mất đi. */}
          <CopyField key={invite.token} label="Link mời" value={`${window.location.origin}/join/${invite.token}`} />
          <p className="text-sm text-muted">
            Ai có link này đều vào được board với quyền “{ROLE_LABELS[invite.role]}”. Hết hạn ngày{" "}
            {formatDueDate(toDateString(new Date(invite.expiresAt)))}.
          </p>
        </>
      )}
      {invite === null && (
        <p className="text-sm text-muted">Tạo link rồi gửi cho người khác. Họ đăng nhập là vào được board.</p>
      )}

      {invite !== undefined && (
        <div className="flex flex-wrap gap-2">
          <RoleSelect value={role} onValueChange={setRole} disabled={busy} aria-label="Quyền của người vào bằng link" />
          <Button
            variant={invite ? "secondary" : "primary"}
            onClick={() => createInvite.mutate(role)}
            disabled={busy}
            title={invite ? "Link đang dùng sẽ hết hiệu lực" : undefined}
          >
            {createInvite.isPending ? "Đang tạo…" : invite ? "Đổi link mới" : "Tạo link mời"}
          </Button>
          {invite && (
            <Button variant="danger" onClick={() => deleteInvite.mutate()} disabled={busy} className="ml-auto">
              {deleteInvite.isPending ? "Đang tắt…" : "Tắt link"}
            </Button>
          )}
        </div>
      )}
      <ErrorText error={error ?? createInvite.error ?? deleteInvite.error} />
    </section>
  );
}

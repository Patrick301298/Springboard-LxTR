"use client";

import { useId, useState, type SubmitEvent } from "react";
import { ErrorText } from "@/components/error-text";
import { RoleSelect } from "@/components/role-select";
import { useAddMember } from "@/hooks/use-members";
import type { AssignableRole } from "@/types/member";

export function AddMemberForm({ boardId }: { boardId: string }) {
  const errorId = useId();
  const [role, setRole] = useState<AssignableRole>("editor");
  const addMember = useAddMember(boardId);

  function handleSubmit(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    const email = String(new FormData(form).get("email"));
    addMember.mutate({ email, role }, { onSuccess: () => form.reset() });
  }

  return (
    <form method="post" onSubmit={handleSubmit} className="flex flex-col gap-2">
      <div className="flex gap-2">
        <input
          name="email"
          type="email"
          required
          maxLength={254}
          autoComplete="off"
          placeholder="Email người đã có tài khoản"
          aria-label="Email người muốn mời"
          aria-invalid={addMember.isError || undefined}
          aria-describedby={addMember.isError ? errorId : undefined}
          className="min-w-0 flex-1 rounded-md border border-current/20 bg-transparent px-3 py-2 text-sm"
        />
        <RoleSelect value={role} onValueChange={setRole} aria-label="Role của người được mời" />
        <button
          type="submit"
          disabled={addMember.isPending}
          className="shrink-0 rounded-md bg-foreground px-4 py-2 text-sm font-medium text-background hover:opacity-90 disabled:opacity-50"
        >
          {addMember.isPending ? "Đang mời…" : "Mời"}
        </button>
      </div>
      <ErrorText id={errorId} error={addMember.error} />
    </form>
  );
}

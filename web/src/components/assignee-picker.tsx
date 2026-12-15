"use client";

import { Avatar } from "@/components/avatar";
import { CardLinkToggle } from "@/components/card-link-toggle";
import { ErrorText } from "@/components/error-text";
import { useMembers } from "@/hooks/use-members";
import type { Card } from "@/types/board";

export function AssigneePicker({ boardId, card }: { boardId: string; card: Card }) {
  const { data: members, error, isPending } = useMembers(boardId);

  return (
    <fieldset className="flex flex-col gap-2">
      <legend className="mb-2 text-sm font-semibold">Giao cho</legend>
      {isPending && <p className="text-sm text-muted">Đang tải…</p>}
      <ErrorText error={error} />
      {members?.map((member) => (
        <CardLinkToggle
          key={member.userId}
          boardId={boardId}
          cardId={card.id}
          link={{ type: "assignees", id: member.userId }}
          linked={card.assignees.some((assignee) => assignee.userId === member.userId)}
        >
          <Avatar userId={member.userId} name={member.displayName} className="size-7 text-[11px]" />
          <span className="min-w-0">
            <span className="block truncate font-medium">{member.displayName}</span>
            <span className="block truncate text-xs text-muted">{member.email}</span>
          </span>
        </CardLinkToggle>
      ))}
    </fieldset>
  );
}

"use client";

import { CardLinkToggle } from "@/components/card-link-toggle";
import { ErrorText } from "@/components/error-text";
import { useMembers } from "@/hooks/use-members";
import type { Card } from "@/types/board";

export function AssigneePicker({ boardId, card }: { boardId: string; card: Card }) {
  const { data: members, error, isPending } = useMembers(boardId);

  return (
    <fieldset className="flex flex-col gap-2">
      <legend className="mb-2 text-sm font-medium">Giao cho</legend>
      {isPending && <p className="text-sm opacity-70">Đang tải…</p>}
      <ErrorText error={error} />
      {members?.map((member) => (
        <CardLinkToggle
          key={member.userId}
          boardId={boardId}
          cardId={card.id}
          link={{ type: "assignees", id: member.userId }}
          linked={card.assignees.some((assignee) => assignee.userId === member.userId)}
        >
          <span className="truncate">
            {member.displayName} <span className="opacity-70">{member.email}</span>
          </span>
        </CardLinkToggle>
      ))}
    </fieldset>
  );
}

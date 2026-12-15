import { Avatar } from "@/components/avatar";
import type { Assignee } from "@/types/board";

export function AssigneeAvatars({ assignees }: { assignees: Assignee[] }) {
  return (
    <span className="flex -space-x-1.5">
      {assignees.map(({ userId, displayName }) => (
        <span key={userId} title={displayName} className="rounded-full ring-2 ring-surface">
          <Avatar userId={userId} name={displayName} className="size-6 text-[10px]" />
          <span className="sr-only">Giao cho {displayName}</span>
        </span>
      ))}
    </span>
  );
}

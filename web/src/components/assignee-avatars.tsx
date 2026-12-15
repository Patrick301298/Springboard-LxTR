import type { Assignee } from "@/types/board";

/** Chữ đầu của từ đầu và từ cuối: "Nguyễn Văn An" thành "NA". */
function initials(name: string): string {
  const words = name.trim().split(/\s+/);
  const picked = words.length > 1 ? [words[0], words[words.length - 1]] : words;
  // Spread để không cắt đôi emoji.
  return picked.map((word) => [...word][0] ?? "").join("").toUpperCase();
}

export function AssigneeAvatars({ assignees }: { assignees: Assignee[] }) {
  return (
    <span className="flex -space-x-1">
      {assignees.map(({ userId, displayName }) => (
        <span
          key={userId}
          title={displayName}
          className="flex size-6 items-center justify-center rounded-full bg-foreground text-[10px] font-semibold text-background ring-2 ring-background"
        >
          <span aria-hidden>{initials(displayName)}</span>
          <span className="sr-only">Giao cho {displayName}</span>
        </span>
      ))}
    </span>
  );
}

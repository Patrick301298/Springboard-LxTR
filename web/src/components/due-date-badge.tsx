"use client";

import { Icon } from "@/components/icon";
import { useToday } from "@/hooks/use-today";
import { dueStatus, formatDueDate, type DueStatus } from "@/lib/due-date";

const STYLES: Record<DueStatus, { className: string; note: string }> = {
  overdue: { className: "bg-danger/10 text-danger", note: " (quá hạn)" },
  today: { className: "bg-note text-[#14161f]", note: " (hôm nay)" },
  upcoming: { className: "bg-current/5 text-muted", note: "" },
};

export function DueDateBadge({ dueDate }: { dueDate: string }) {
  const today = useToday();
  const { className, note } = STYLES[today ? dueStatus(dueDate, today) : "upcoming"];

  // Có cả chữ, không chỉ báo bằng màu.
  return (
    <span className={`inline-flex items-center gap-1 rounded px-1.5 py-0.5 text-xs font-medium ${className}`}>
      <Icon name="calendar" className="size-3.5" />
      <span>
        Hạn {formatDueDate(dueDate)}
        {note}
      </span>
    </span>
  );
}

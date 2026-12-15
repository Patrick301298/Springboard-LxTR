"use client";

import { useToday } from "@/hooks/use-today";
import { dueStatus, formatDueDate, type DueStatus } from "@/lib/due-date";

const STYLES: Record<DueStatus, { className: string; note: string }> = {
  overdue: { className: "text-red-600 dark:text-red-400", note: " (quá hạn)" },
  today: { className: "text-amber-700 dark:text-amber-400", note: " (hôm nay)" },
  upcoming: { className: "opacity-70", note: "" },
};

export function DueDateBadge({ dueDate }: { dueDate: string }) {
  const today = useToday();
  const { className, note } = STYLES[today ? dueStatus(dueDate, today) : "upcoming"];

  // Có cả chữ, không chỉ báo bằng màu.
  return (
    <span className={`text-xs ${className}`}>
      Hạn {formatDueDate(dueDate)}
      {note}
    </span>
  );
}

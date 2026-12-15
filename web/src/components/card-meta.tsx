import { AssigneeAvatars } from "@/components/assignee-avatars";
import { DueDateBadge } from "@/components/due-date-badge";
import { LabelBadge } from "@/components/label-badge";
import type { Card, Label } from "@/types/board";

/** Dòng label, hạn và người được giao. Không render gì nếu card không có cái nào. */
export function CardMeta({ card, labels }: { card: Card; labels: Label[] }) {
  const cardLabels = labels.filter((label) => card.labelIds.includes(label.id));
  if (cardLabels.length === 0 && !card.dueDate && card.assignees.length === 0) return null;

  return (
    <span className="mt-2 flex flex-wrap items-center gap-1.5">
      {cardLabels.map((label) => (
        <LabelBadge key={label.id} label={label} />
      ))}
      {card.dueDate && <DueDateBadge dueDate={card.dueDate} />}
      {card.assignees.length > 0 && (
        <span className="ml-auto">
          <AssigneeAvatars assignees={card.assignees} />
        </span>
      )}
    </span>
  );
}

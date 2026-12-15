import { LABEL_COLORS } from "@/lib/label-colors";
import type { Label } from "@/types/board";

export function LabelBadge({ label }: { label: Label }) {
  return (
    <span className={`rounded px-1.5 py-0.5 text-xs font-medium wrap-anywhere ${LABEL_COLORS[label.color].className}`}>
      {label.name}
    </span>
  );
}

import { CardMeta } from "@/components/card-meta";
import type { Card, Label } from "@/types/board";

interface CardFaceProps {
  card: Card;
  /** Mọi label của board. */
  labels: Label[];
  /** Đang được nhấc lên để kéo. */
  lifted?: boolean;
}

/** Phần nhìn của card, dùng chung cho card trong list và bản sao bay theo con trỏ. */
export function CardFace({ card, labels, lifted = false }: CardFaceProps) {
  return (
    <span
      className={`block rounded-lg border bg-surface p-3 text-left text-sm text-foreground transition-shadow ${
        lifted ? "rotate-3 cursor-grabbing border-transparent shadow-2xl" : "border-transparent shadow-sm hover:border-primary dark:border-line"
      }`}
    >
      <span className="block font-medium wrap-anywhere">{card.title}</span>
      {card.description && <span className="mt-1 line-clamp-2 text-muted wrap-anywhere">{card.description}</span>}
      <CardMeta card={card} labels={labels} />
    </span>
  );
}

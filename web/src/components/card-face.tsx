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
      className={`block rounded-md border bg-background p-3 text-left text-sm ${
        lifted ? "cursor-grabbing border-current/30 shadow-lg" : "border-current/10 shadow-xs hover:border-current/30"
      }`}
    >
      <span className="block wrap-anywhere">{card.title}</span>
      {card.description && <span className="mt-1 line-clamp-2 opacity-70 wrap-anywhere">{card.description}</span>}
      <CardMeta card={card} labels={labels} />
    </span>
  );
}

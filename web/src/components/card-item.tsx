"use client";

import { useState } from "react";
import { CardDialog } from "@/components/card-dialog";
import type { Card } from "@/types/board";

interface CardItemProps {
  boardId: string;
  card: Card;
  canEdit: boolean;
}

export function CardItem({ boardId, card, canEdit }: CardItemProps) {
  const [open, setOpen] = useState(false);

  return (
    <>
      <button
        type="button"
        onClick={() => setOpen(true)}
        className="w-full rounded-md border border-current/10 bg-background p-3 text-left text-sm shadow-xs hover:border-current/30"
      >
        <span className="block wrap-anywhere">{card.title}</span>
        {card.description && (
          <span className="mt-1 line-clamp-2 opacity-70 wrap-anywhere">{card.description}</span>
        )}
      </button>
      {open && <CardDialog boardId={boardId} card={card} canEdit={canEdit} onClose={() => setOpen(false)} />}
    </>
  );
}

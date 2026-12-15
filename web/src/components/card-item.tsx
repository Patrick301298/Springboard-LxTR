"use client";

import { useSortable } from "@dnd-kit/sortable";
import { CSS } from "@dnd-kit/utilities";
import { useState } from "react";
import { CardDialog } from "@/components/card-dialog";
import { CardFace } from "@/components/card-face";
import type { DropData } from "@/lib/card-collision";
import type { Card, Label } from "@/types/board";

interface CardItemProps {
  boardId: string;
  card: Card;
  labels: Label[];
  canEdit: boolean;
}

export function CardItem({ boardId, card, labels, canEdit }: CardItemProps) {
  const [open, setOpen] = useState(false);
  const { setNodeRef, setActivatorNodeRef, attributes, listeners, transform, transition, isDragging } = useSortable({
    id: card.id,
    data: { type: "card", listId: card.listId } satisfies DropData,
    disabled: !canEdit,
  });

  return (
    <li
      ref={setNodeRef}
      style={{ transform: CSS.Translate.toString(transform), transition }}
      className={isDragging ? "opacity-40" : undefined}
    >
      {/* Người chỉ xem thì không gắn gì của dnd-kit, để trình đọc màn hình không báo là kéo được. */}
      <button
        ref={setActivatorNodeRef}
        type="button"
        onClick={() => setOpen(true)}
        className="w-full rounded-md"
        {...(canEdit && { ...attributes, ...listeners })}
      >
        <CardFace card={card} labels={labels} />
      </button>
      {open && (
        <CardDialog boardId={boardId} card={card} labels={labels} canEdit={canEdit} onClose={() => setOpen(false)} />
      )}
    </li>
  );
}

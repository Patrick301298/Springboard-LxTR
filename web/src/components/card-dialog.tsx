"use client";

import { useEffect, useRef } from "react";
import { CardForm } from "@/components/card-form";
import type { Card } from "@/types/board";

interface CardDialogProps {
  boardId: string;
  card: Card;
  canEdit: boolean;
  onClose: () => void;
}

export function CardDialog({ boardId, card, canEdit, onClose }: CardDialogProps) {
  const dialogRef = useRef<HTMLDialogElement>(null);

  // showModal() thay vì thuộc tính open: trình duyệt lo giữ focus bên trong, phím Esc và lớp nền.
  useEffect(() => dialogRef.current?.showModal(), []);

  return (
    <dialog
      ref={dialogRef}
      onClose={onClose}
      aria-label={card.title}
      className="m-auto w-full max-w-lg rounded-lg bg-background p-6 text-foreground shadow-xl backdrop:bg-black/50"
    >
      {canEdit ? (
        <CardForm boardId={boardId} card={card} onClose={onClose} />
      ) : (
        <div className="flex flex-col gap-4">
          <h2 className="text-lg font-semibold wrap-anywhere">{card.title}</h2>
          <p className="text-sm whitespace-pre-wrap wrap-anywhere">{card.description ?? "Không có mô tả."}</p>
          <button
            type="button"
            onClick={onClose}
            className="self-start rounded-md border border-current/20 px-4 py-2 text-sm font-medium hover:bg-current/5"
          >
            Đóng
          </button>
        </div>
      )}
    </dialog>
  );
}

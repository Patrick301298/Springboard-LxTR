"use client";

import { CardForm } from "@/components/card-form";
import { Modal } from "@/components/modal";
import type { Card } from "@/types/board";

interface CardDialogProps {
  boardId: string;
  card: Card;
  canEdit: boolean;
  onClose: () => void;
}

export function CardDialog({ boardId, card, canEdit, onClose }: CardDialogProps) {
  return (
    <Modal label={card.title} onClose={onClose}>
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
    </Modal>
  );
}

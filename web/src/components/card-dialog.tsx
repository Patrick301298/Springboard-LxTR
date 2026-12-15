"use client";

import { AssigneePicker } from "@/components/assignee-picker";
import { CardForm } from "@/components/card-form";
import { CardMeta } from "@/components/card-meta";
import { LabelPicker } from "@/components/label-picker";
import { Modal } from "@/components/modal";
import type { Card, Label } from "@/types/board";

interface CardDialogProps {
  boardId: string;
  card: Card;
  labels: Label[];
  canEdit: boolean;
  onClose: () => void;
}

export function CardDialog({ boardId, card, labels, canEdit, onClose }: CardDialogProps) {
  return (
    <Modal label={card.title} onClose={onClose}>
      {canEdit ? (
        <div className="flex flex-col gap-6">
          <CardForm boardId={boardId} card={card} onClose={onClose} />
          {/* Nằm ngoài form: người và label lưu ngay khi chọn, không chờ bấm Lưu. */}
          <div className="flex flex-col gap-4 border-t border-current/10 pt-4">
            <p className="text-sm opacity-70">Các mục dưới đây được lưu ngay khi chọn.</p>
            <AssigneePicker boardId={boardId} card={card} />
            <LabelPicker boardId={boardId} card={card} labels={labels} />
          </div>
        </div>
      ) : (
        <div className="flex flex-col gap-4">
          <h2 className="text-lg font-semibold wrap-anywhere">{card.title}</h2>
          <CardMeta card={card} labels={labels} />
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

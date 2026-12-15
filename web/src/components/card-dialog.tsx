"use client";

import { AssigneePicker } from "@/components/assignee-picker";
import { Button } from "@/components/button";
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
    <Modal label={card.title} size={canEdit ? "lg" : "md"} onClose={onClose}>
      {canEdit ? (
        <div className="grid gap-8 md:grid-cols-[minmax(0,3fr)_minmax(0,2fr)]">
          <CardForm boardId={boardId} card={card} onClose={onClose} />
          {/* Nằm ngoài form: người và label lưu ngay khi chọn, không chờ bấm Lưu. */}
          <div className="flex flex-col gap-6 border-line max-md:border-t max-md:pt-6 md:border-l md:pl-8">
            <AssigneePicker boardId={boardId} card={card} />
            <LabelPicker boardId={boardId} card={card} labels={labels} />
            <p className="text-sm text-muted">Người và label được lưu ngay khi chọn.</p>
          </div>
        </div>
      ) : (
        <div className="flex flex-col gap-4">
          <h2 className="text-xl font-bold wrap-anywhere">{card.title}</h2>
          <CardMeta card={card} labels={labels} />
          <p className="text-sm whitespace-pre-wrap wrap-anywhere">{card.description ?? "Không có mô tả."}</p>
          <Button onClick={onClose} className="self-start">
            Đóng
          </Button>
        </div>
      )}
    </Modal>
  );
}

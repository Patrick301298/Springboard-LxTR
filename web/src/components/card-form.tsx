"use client";

import { useId, useState, type SubmitEvent } from "react";
import { Button } from "@/components/button";
import { CardConflict } from "@/components/card-conflict";
import { ConfirmDelete } from "@/components/confirm-delete";
import { ErrorText } from "@/components/error-text";
import { useDeleteCard, useUpdateCard } from "@/hooks/use-board-mutation";
import { useCardDraft } from "@/hooks/use-card-draft";
import type { Card } from "@/types/board";

interface CardFormProps {
  boardId: string;
  card: Card;
  onClose: () => void;
}

export function CardForm({ boardId, card, onClose }: CardFormProps) {
  const id = useId();
  const [confirming, setConfirming] = useState(false);
  const draft = useCardDraft(card);
  const updateCard = useUpdateCard(boardId, card.id);
  const deleteCard = useDeleteCard(boardId, card.id);
  // Lưu xong, board tải lại trước khi form đóng: version mới lúc đó là của chính mình.
  const conflict = draft.isStale && !updateCard.isPending && !updateCard.isSuccess;

  function handleSubmit(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault();
    // Không có gì để lưu. Gửi đi chỉ làm tăng version, gây xung đột vô ích cho người khác.
    if (!draft.isDirty) return onClose();

    const { title, description, dueDate } = draft.values;
    updateCard.mutate({ title, description, dueDate: dueDate || null, version: draft.version }, { onSuccess: onClose });
  }

  function resolve(choose: () => void) {
    choose();
    updateCard.reset();
  }

  return (
    <>
      <form method="post" onSubmit={handleSubmit} className="flex flex-col gap-4">
        <div className="flex flex-col gap-1.5">
          <label htmlFor={`${id}-title`} className="text-sm font-semibold">
            Tiêu đề
          </label>
          <input
            id={`${id}-title`}
            name="title"
            required
            maxLength={200}
            value={draft.values.title}
            onChange={(event) => draft.edit({ title: event.target.value })}
            className="field text-lg font-semibold"
          />
        </div>
        <div className="flex flex-col gap-1.5">
          <label htmlFor={`${id}-description`} className="text-sm font-semibold">
            Mô tả
          </label>
          <textarea
            id={`${id}-description`}
            name="description"
            rows={6}
            maxLength={5000}
            value={draft.values.description}
            onChange={(event) => draft.edit({ description: event.target.value })}
            className="field text-sm"
          />
        </div>
        <div className="flex flex-col gap-1.5">
          <label htmlFor={`${id}-due-date`} className="text-sm font-semibold">
            Hạn
          </label>
          <input
            id={`${id}-due-date`}
            name="dueDate"
            type="date"
            value={draft.values.dueDate}
            onChange={(event) => draft.edit({ dueDate: event.target.value })}
            className="field self-start text-sm"
          />
        </div>

        {conflict ? (
          <CardConflict
            theirChanges={draft.theirChanges}
            onKeepMine={() => resolve(draft.keepMine)}
            onDiscardMine={() => resolve(draft.discardMine)}
          />
        ) : (
          <ErrorText error={updateCard.error} />
        )}

        <div className="flex gap-2">
          <Button
            type="submit"
            variant="primary"
            // Đang xung đột thì phải chọn trước đã, lưu lúc này chắc chắn bị 409.
            disabled={updateCard.isPending || conflict}
          >
            {updateCard.isPending ? "Đang lưu…" : "Lưu"}
          </Button>
          <Button variant="ghost" onClick={onClose}>
            Hủy
          </Button>
          <Button variant="danger" icon="trash" onClick={() => setConfirming(true)} disabled={updateCard.isPending} className="ml-auto">
            Xóa card
          </Button>
        </div>
      </form>
      {/* Nằm ngoài form để các nút bên trong không dính tới việc lưu. */}
      {confirming && (
        <ConfirmDelete
          mutation={deleteCard}
          title={`Xóa card "${card.title}"?`}
          confirmLabel="Xóa card"
          onClose={() => setConfirming(false)}
          onDeleted={onClose}
        >
          Card sẽ mất với mọi thành viên. Không khôi phục được.
        </ConfirmDelete>
      )}
    </>
  );
}

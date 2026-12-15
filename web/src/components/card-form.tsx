"use client";

import { useId, type SubmitEvent } from "react";
import { CardConflict } from "@/components/card-conflict";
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
  const draft = useCardDraft(card);
  const updateCard = useUpdateCard(boardId, card.id);
  const deleteCard = useDeleteCard(boardId, card.id);
  const pending = updateCard.isPending || deleteCard.isPending;
  // Lưu xong, board tải lại trước khi form đóng: version mới lúc đó là của chính mình.
  const conflict = draft.isStale && !updateCard.isPending && !updateCard.isSuccess;

  function handleSubmit(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault();
    // Không có gì để lưu. Gửi đi chỉ làm tăng version, gây xung đột vô ích cho người khác.
    if (!draft.isDirty) return onClose();

    const { title, description, dueDate } = draft.values;
    updateCard.mutate({ title, description, dueDate: dueDate || null, version: draft.version }, { onSuccess: onClose });
  }

  function handleDelete() {
    if (window.confirm(`Xóa card "${card.title}"?`)) deleteCard.mutate(undefined, { onSuccess: onClose });
  }

  function resolve(choose: () => void) {
    choose();
    updateCard.reset();
  }

  return (
    <form method="post" onSubmit={handleSubmit} className="flex flex-col gap-4">
      <div className="flex flex-col gap-1">
        <label htmlFor={`${id}-title`} className="text-sm font-medium">
          Tiêu đề
        </label>
        <input
          id={`${id}-title`}
          name="title"
          required
          maxLength={200}
          value={draft.values.title}
          onChange={(event) => draft.edit({ title: event.target.value })}
          className="rounded-md border border-current/20 bg-transparent px-3 py-2"
        />
      </div>
      <div className="flex flex-col gap-1">
        <label htmlFor={`${id}-description`} className="text-sm font-medium">
          Mô tả
        </label>
        <textarea
          id={`${id}-description`}
          name="description"
          rows={6}
          maxLength={5000}
          value={draft.values.description}
          onChange={(event) => draft.edit({ description: event.target.value })}
          className="rounded-md border border-current/20 bg-transparent px-3 py-2 text-sm"
        />
      </div>
      <div className="flex flex-col gap-1">
        <label htmlFor={`${id}-due-date`} className="text-sm font-medium">
          Hạn
        </label>
        <input
          id={`${id}-due-date`}
          name="dueDate"
          type="date"
          value={draft.values.dueDate}
          onChange={(event) => draft.edit({ dueDate: event.target.value })}
          className="self-start rounded-md border border-current/20 bg-transparent px-3 py-2 text-sm dark:scheme-dark"
        />
      </div>

      {conflict ? (
        <CardConflict
          theirChanges={draft.theirChanges}
          onKeepMine={() => resolve(draft.keepMine)}
          onDiscardMine={() => resolve(draft.discardMine)}
        />
      ) : (
        <ErrorText error={updateCard.error ?? deleteCard.error} />
      )}

      <div className="flex gap-2">
        <button
          type="submit"
          // Đang xung đột thì phải chọn trước đã, lưu lúc này chắc chắn bị 409.
          disabled={pending || conflict}
          className="rounded-md bg-foreground px-4 py-2 text-sm font-medium text-background hover:opacity-90 disabled:opacity-50"
        >
          {updateCard.isPending ? "Đang lưu…" : "Lưu"}
        </button>
        <button type="button" onClick={onClose} className="rounded-md px-4 py-2 text-sm hover:bg-current/5">
          Hủy
        </button>
        <button
          type="button"
          onClick={handleDelete}
          disabled={pending}
          className="ml-auto rounded-md px-4 py-2 text-sm text-red-600 hover:bg-red-600/10 disabled:opacity-50 dark:text-red-400"
        >
          Xóa card
        </button>
      </div>
    </form>
  );
}

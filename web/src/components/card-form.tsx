"use client";

import { useId, type SubmitEvent } from "react";
import { ErrorText } from "@/components/error-text";
import { useDeleteCard, useUpdateCard } from "@/hooks/use-board-mutation";
import type { Card } from "@/types/board";

interface CardFormProps {
  boardId: string;
  card: Card;
  onClose: () => void;
}

export function CardForm({ boardId, card, onClose }: CardFormProps) {
  const id = useId();
  const updateCard = useUpdateCard(boardId, card.id);
  const deleteCard = useDeleteCard(boardId, card.id);
  const pending = updateCard.isPending || deleteCard.isPending;

  function handleSubmit(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    updateCard.mutate(
      {
        title: String(form.get("title")),
        description: String(form.get("description")),
        // Ô ngày để trống cho chuỗi rỗng, API cần null.
        dueDate: String(form.get("dueDate")) || null,
      },
      { onSuccess: onClose },
    );
  }

  function handleDelete() {
    if (window.confirm(`Xóa card "${card.title}"?`)) deleteCard.mutate(undefined, { onSuccess: onClose });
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
          defaultValue={card.title}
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
          defaultValue={card.description ?? ""}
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
          defaultValue={card.dueDate ?? ""}
          className="self-start rounded-md border border-current/20 bg-transparent px-3 py-2 text-sm dark:scheme-dark"
        />
      </div>

      <ErrorText error={updateCard.error ?? deleteCard.error} />

      <div className="flex gap-2">
        <button
          type="submit"
          disabled={pending}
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

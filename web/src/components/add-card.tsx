"use client";

import { useState } from "react";
import { Icon } from "@/components/icon";
import { InlineForm } from "@/components/inline-form";
import { useCreateCard } from "@/hooks/use-board-mutation";

export function AddCard({ boardId, listId }: { boardId: string; listId: string }) {
  const [open, setOpen] = useState(false);
  const createCard = useCreateCard(boardId, listId);

  function close() {
    setOpen(false);
    createCard.reset();
  }

  return open ? (
    <InlineForm mutation={createCard} label="Tiêu đề card" submitLabel="Thêm card" maxLength={200} onCancel={close} />
  ) : (
    <button
      type="button"
      onClick={() => setOpen(true)}
      className="flex w-full items-center gap-2 rounded-lg px-2 py-2 text-left text-sm font-medium text-muted transition-colors hover:bg-current/10 hover:text-foreground"
    >
      <Icon name="plus" />
      Thêm card
    </button>
  );
}

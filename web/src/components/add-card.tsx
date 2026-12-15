"use client";

import { useState } from "react";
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
      className="w-full rounded-md px-2 py-1.5 text-left text-sm opacity-70 hover:bg-current/5 hover:opacity-100"
    >
      + Thêm card
    </button>
  );
}

"use client";

import { useState } from "react";
import { InlineForm } from "@/components/inline-form";
import { useCreateList } from "@/hooks/use-board-mutation";

export function AddList({ boardId }: { boardId: string }) {
  const [open, setOpen] = useState(false);
  const createList = useCreateList(boardId);

  function close() {
    setOpen(false);
    createList.reset();
  }

  return (
    <div className="w-72 shrink-0 self-start rounded-lg bg-current/5 p-3">
      {open ? (
        <InlineForm mutation={createList} label="Tên list" submitLabel="Thêm list" maxLength={100} onCancel={close} />
      ) : (
        <button type="button" onClick={() => setOpen(true)} className="w-full text-left text-sm font-medium">
          + Thêm list
        </button>
      )}
    </div>
  );
}

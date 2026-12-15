"use client";

import { useState } from "react";
import { Icon } from "@/components/icon";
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
    <div className="w-72 shrink-0 self-start">
      {open ? (
        <div className="rounded-xl bg-sunken p-3 text-foreground shadow-sm">
          <InlineForm mutation={createList} label="Tên list" submitLabel="Thêm list" maxLength={100} onCancel={close} />
        </div>
      ) : (
        <button
          type="button"
          onClick={() => setOpen(true)}
          className="flex w-full items-center gap-2 rounded-xl border border-dashed border-current/30 px-4 py-3 text-sm font-medium text-muted transition-colors hover:bg-sunken hover:text-foreground"
        >
          <Icon name="plus" />
          Thêm list
        </button>
      )}
    </div>
  );
}

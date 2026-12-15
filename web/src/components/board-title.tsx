"use client";

import { useState } from "react";
import { IconButton } from "@/components/icon-button";
import { InlineForm } from "@/components/inline-form";
import { useRenameBoard } from "@/hooks/use-board-mutation";
import type { Board } from "@/types/board";

export function BoardTitle({ board }: { board: Board }) {
  const [renaming, setRenaming] = useState(false);
  const renameBoard = useRenameBoard(board.id);

  function stopRenaming() {
    setRenaming(false);
    renameBoard.reset();
  }

  if (renaming) {
    return (
      <div className="w-full max-w-sm rounded-xl bg-sunken p-3 text-foreground">
        <InlineForm
          mutation={renameBoard}
          label="Tên board"
          submitLabel="Lưu"
          maxLength={100}
          defaultValue={board.name}
          onCancel={stopRenaming}
          onSaved={stopRenaming}
        />
      </div>
    );
  }

  return (
    <div className="flex min-w-0 items-center gap-1.5">
      <span aria-hidden className="mr-1.5 size-5 shrink-0 rounded-md bg-(--board)" />
      <h1 className="text-2xl font-bold wrap-anywhere">{board.name}</h1>
      {board.role !== "viewer" && (
        <IconButton icon="pencil" aria-label="Đổi tên board" onClick={() => setRenaming(true)} />
      )}
    </div>
  );
}

"use client";

import { useState } from "react";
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
      <div className="w-full max-w-sm">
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
    <div className="flex min-w-0 items-baseline gap-3">
      <h1 className="text-2xl font-semibold wrap-anywhere">{board.name}</h1>
      {board.role !== "viewer" && (
        <button
          type="button"
          onClick={() => setRenaming(true)}
          aria-label="Đổi tên board"
          className="shrink-0 text-sm opacity-70 hover:underline hover:opacity-100"
        >
          Sửa
        </button>
      )}
    </div>
  );
}

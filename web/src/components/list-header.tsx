"use client";

import { useState } from "react";
import { ErrorText } from "@/components/error-text";
import { InlineForm } from "@/components/inline-form";
import { useDeleteList, useRenameList } from "@/hooks/use-board-mutation";
import type { BoardList } from "@/types/board";

interface ListHeaderProps {
  boardId: string;
  list: BoardList;
  canEdit: boolean;
}

export function ListHeader({ boardId, list, canEdit }: ListHeaderProps) {
  const [renaming, setRenaming] = useState(false);
  const renameList = useRenameList(boardId, list.id);
  const deleteList = useDeleteList(boardId, list.id);

  function stopRenaming() {
    setRenaming(false);
    renameList.reset();
  }

  function handleDelete() {
    const contents = list.cards.length > 0 ? ` cùng ${list.cards.length} card bên trong` : "";
    if (window.confirm(`Xóa list "${list.name}"${contents}?`)) deleteList.mutate();
  }

  if (renaming) {
    return (
      <InlineForm
        mutation={renameList}
        label="Tên list"
        submitLabel="Lưu"
        maxLength={100}
        defaultValue={list.name}
        onCancel={stopRenaming}
        onSaved={stopRenaming}
      />
    );
  }

  return (
    <div>
      <div className="flex items-baseline gap-2">
        <h2 className="mr-auto font-medium wrap-anywhere">{list.name}</h2>
        <span className="text-sm opacity-70">{list.cards.length}</span>
        {canEdit && (
          <>
            <button
              type="button"
              onClick={() => setRenaming(true)}
              aria-label={`Đổi tên list ${list.name}`}
              className="text-sm opacity-70 hover:underline hover:opacity-100"
            >
              Sửa
            </button>
            <button
              type="button"
              onClick={handleDelete}
              disabled={deleteList.isPending}
              aria-label={`Xóa list ${list.name}`}
              className="text-sm opacity-70 hover:underline hover:opacity-100 disabled:opacity-40"
            >
              Xóa
            </button>
          </>
        )}
      </div>
      <ErrorText error={deleteList.error} />
    </div>
  );
}

"use client";

import { useState } from "react";
import { ConfirmDelete } from "@/components/confirm-delete";
import { IconButton } from "@/components/icon-button";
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
  const [confirming, setConfirming] = useState(false);
  const renameList = useRenameList(boardId, list.id);
  const deleteList = useDeleteList(boardId, list.id);

  function stopRenaming() {
    setRenaming(false);
    renameList.reset();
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
      <div className="flex min-h-8 items-center gap-2 pl-1">
        <h2 className="font-semibold wrap-anywhere">{list.name}</h2>
        <span className="mr-auto rounded-full bg-current/10 px-2 text-xs leading-5 font-semibold">{list.cards.length}</span>
        {canEdit && (
          <div className="flex shrink-0">
            <IconButton
              icon="pencil"
              aria-label={`Đổi tên list ${list.name}`}
              onClick={() => setRenaming(true)}
            />
            <IconButton
              icon="trash"
              aria-label={`Xóa list ${list.name}`}
              onClick={() => setConfirming(true)}
            />
          </div>
        )}
      </div>
      {confirming && (
        <ConfirmDelete
          mutation={deleteList}
          title={`Xóa list "${list.name}"?`}
          confirmLabel="Xóa list"
          onClose={() => setConfirming(false)}
        >
          {list.cards.length > 0 && `${list.cards.length} card bên trong cũng bị xóa. `}Không khôi phục được.
        </ConfirmDelete>
      )}
    </div>
  );
}

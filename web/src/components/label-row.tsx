"use client";

import { useState } from "react";
import { CardLinkToggle } from "@/components/card-link-toggle";
import { ConfirmDelete } from "@/components/confirm-delete";
import { IconButton } from "@/components/icon-button";
import { LabelBadge } from "@/components/label-badge";
import { LabelForm } from "@/components/label-form";
import { useDeleteLabel, useUpdateLabel } from "@/hooks/use-labels";
import type { Card, Label } from "@/types/board";

export function LabelRow({ boardId, card, label }: { boardId: string; card: Card; label: Label }) {
  const [editing, setEditing] = useState(false);
  const [confirming, setConfirming] = useState(false);
  const updateLabel = useUpdateLabel(boardId, label.id);
  const deleteLabel = useDeleteLabel(boardId, label.id);

  function stopEditing() {
    setEditing(false);
    updateLabel.reset();
  }

  if (editing) return <LabelForm mutation={updateLabel} label={label} onDone={stopEditing} />;

  return (
    <div>
      <div className="flex items-center gap-2">
        <div className="mr-auto min-w-0">
          <CardLinkToggle
            boardId={boardId}
            cardId={card.id}
            link={{ type: "labels", id: label.id }}
            linked={card.labelIds.includes(label.id)}
          >
            <LabelBadge label={label} />
          </CardLinkToggle>
        </div>
        <div className="flex shrink-0">
          <IconButton icon="pencil" aria-label={`Sửa label ${label.name}`} onClick={() => setEditing(true)} />
          <IconButton
            icon="trash"
            aria-label={`Xóa label ${label.name}`}
            onClick={() => setConfirming(true)}
          />
        </div>
      </div>
      {confirming && (
        <ConfirmDelete
          mutation={deleteLabel}
          title={`Xóa label "${label.name}"?`}
          confirmLabel="Xóa label"
          onClose={() => setConfirming(false)}
        >
          Label này cũng được gỡ khỏi mọi card trong board. Không khôi phục được.
        </ConfirmDelete>
      )}
    </div>
  );
}

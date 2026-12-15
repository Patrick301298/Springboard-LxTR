"use client";

import { useState } from "react";
import { CardLinkToggle } from "@/components/card-link-toggle";
import { ErrorText } from "@/components/error-text";
import { LabelBadge } from "@/components/label-badge";
import { LabelForm } from "@/components/label-form";
import { useDeleteLabel, useUpdateLabel } from "@/hooks/use-labels";
import type { Card, Label } from "@/types/board";

export function LabelRow({ boardId, card, label }: { boardId: string; card: Card; label: Label }) {
  const [editing, setEditing] = useState(false);
  const updateLabel = useUpdateLabel(boardId, label.id);
  const deleteLabel = useDeleteLabel(boardId, label.id);

  function stopEditing() {
    setEditing(false);
    updateLabel.reset();
  }

  function handleDelete() {
    if (window.confirm(`Xóa label "${label.name}" khỏi board và mọi card?`)) deleteLabel.mutate();
  }

  if (editing) return <LabelForm mutation={updateLabel} label={label} onDone={stopEditing} />;

  return (
    <div>
      <div className="flex items-center gap-3">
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
        <button
          type="button"
          onClick={() => setEditing(true)}
          aria-label={`Sửa label ${label.name}`}
          className="text-sm opacity-70 hover:underline hover:opacity-100"
        >
          Sửa
        </button>
        <button
          type="button"
          onClick={handleDelete}
          disabled={deleteLabel.isPending}
          aria-label={`Xóa label ${label.name}`}
          className="text-sm opacity-70 hover:underline hover:opacity-100 disabled:opacity-40"
        >
          Xóa
        </button>
      </div>
      <ErrorText error={deleteLabel.error} />
    </div>
  );
}

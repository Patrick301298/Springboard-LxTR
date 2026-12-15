"use client";

import { useState } from "react";
import { LabelForm } from "@/components/label-form";
import { LabelRow } from "@/components/label-row";
import { useCreateLabel } from "@/hooks/use-labels";
import type { Card, Label } from "@/types/board";

export function LabelPicker({ boardId, card, labels }: { boardId: string; card: Card; labels: Label[] }) {
  const [creating, setCreating] = useState(false);
  const createLabel = useCreateLabel(boardId, card.id);

  function stopCreating() {
    setCreating(false);
    createLabel.reset();
  }

  return (
    <fieldset className="flex flex-col gap-2">
      <legend className="mb-2 text-sm font-medium">Label</legend>
      {labels.map((label) => (
        <LabelRow key={label.id} boardId={boardId} card={card} label={label} />
      ))}
      {creating ? (
        <LabelForm mutation={createLabel} onDone={stopCreating} />
      ) : (
        <button
          type="button"
          onClick={() => setCreating(true)}
          className="self-start text-sm opacity-70 hover:underline hover:opacity-100"
        >
          + Tạo label
        </button>
      )}
    </fieldset>
  );
}

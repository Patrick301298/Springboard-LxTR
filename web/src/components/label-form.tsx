"use client";

import type { UseMutationResult } from "@tanstack/react-query";
import type { SubmitEvent } from "react";
import { Button } from "@/components/button";
import { ErrorText } from "@/components/error-text";
import type { LabelContent } from "@/hooks/use-labels";
import { LABEL_COLORS } from "@/lib/label-colors";
import type { Label, LabelColor } from "@/types/board";

interface LabelFormProps {
  mutation: UseMutationResult<void, Error, LabelContent>;
  /** Không truyền là đang tạo mới. */
  label?: Label;
  onDone: () => void;
}

export function LabelForm({ mutation, label, onDone }: LabelFormProps) {
  function handleSubmit(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    mutation.mutate(
      { name: String(form.get("name")), color: form.get("color") as LabelColor },
      { onSuccess: onDone },
    );
  }

  return (
    <form method="post" onSubmit={handleSubmit} className="flex flex-col gap-2">
      <div className="flex gap-2">
        <input
          name="name"
          required
          autoFocus
          autoComplete="off"
          maxLength={50}
          defaultValue={label?.name}
          placeholder="Tên label"
          aria-label="Tên label"
          className="field min-w-0 flex-1 text-sm"
        />
        <select
          name="color"
          defaultValue={label?.color ?? "blue"}
          aria-label="Màu label"
          className="field text-sm"
        >
          {Object.entries(LABEL_COLORS).map(([color, { name }]) => (
            <option key={color} value={color}>
              {name}
            </option>
          ))}
        </select>
      </div>
      <ErrorText error={mutation.error} />
      <div className="flex gap-2">
        <Button type="submit" variant="primary" size="sm" disabled={mutation.isPending}>
          {mutation.isPending ? "Đang lưu…" : label ? "Lưu label" : "Tạo label"}
        </Button>
        <Button variant="ghost" size="sm" onClick={onDone}>
          Hủy
        </Button>
      </div>
    </form>
  );
}

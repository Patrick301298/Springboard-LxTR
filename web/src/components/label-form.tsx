"use client";

import type { UseMutationResult } from "@tanstack/react-query";
import type { SubmitEvent } from "react";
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
          className="min-w-0 flex-1 rounded-md border border-current/20 bg-transparent px-3 py-1.5 text-sm"
        />
        <select
          name="color"
          defaultValue={label?.color ?? "blue"}
          aria-label="Màu label"
          className="rounded-md border border-current/20 bg-background px-2 py-1.5 text-sm"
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
        <button
          type="submit"
          disabled={mutation.isPending}
          className="rounded-md bg-foreground px-3 py-1.5 text-sm font-medium text-background hover:opacity-90 disabled:opacity-50"
        >
          {mutation.isPending ? "Đang lưu…" : label ? "Lưu label" : "Tạo label"}
        </button>
        <button type="button" onClick={onDone} className="rounded-md px-3 py-1.5 text-sm hover:bg-current/5">
          Hủy
        </button>
      </div>
    </form>
  );
}

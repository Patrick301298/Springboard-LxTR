"use client";

import type { UseMutationResult } from "@tanstack/react-query";
import { useId, type SubmitEvent } from "react";
import { Button } from "@/components/button";
import { ErrorText } from "@/components/error-text";

interface InlineFormProps {
  /** Nhận nội dung ô nhập. */
  mutation: UseMutationResult<unknown, Error, string>;
  label: string;
  submitLabel: string;
  maxLength: number;
  defaultValue?: string;
  onCancel: () => void;
  /** Không truyền thì form ở lại và xóa trắng, để nhập tiếp cái sau. */
  onSaved?: () => void;
}

/** Form một ô nhập, dùng để thêm list, thêm card và đổi tên list. Esc để hủy. */
export function InlineForm({
  mutation,
  label,
  submitLabel,
  maxLength,
  defaultValue,
  onCancel,
  onSaved,
}: InlineFormProps) {
  const errorId = useId();

  function handleSubmit(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    const value = new FormData(form).get("value");
    if (typeof value !== "string" || mutation.isPending) return;

    mutation.mutate(value, { onSuccess: onSaved ?? (() => form.reset()) });
  }

  return (
    <form
      method="post"
      onSubmit={handleSubmit}
      onKeyDown={(event) => event.key === "Escape" && onCancel()}
      className="flex flex-col gap-2"
    >
      {/* readOnly thay vì disabled khi đang lưu, để ô nhập không mất focus. */}
      <input
        name="value"
        required
        autoFocus
        autoComplete="off"
        readOnly={mutation.isPending}
        maxLength={maxLength}
        defaultValue={defaultValue}
        placeholder={label}
        aria-label={label}
        aria-invalid={mutation.isError || undefined}
        aria-describedby={mutation.isError ? errorId : undefined}
        className="field w-full text-sm"
      />
      <ErrorText id={errorId} error={mutation.error} />
      <div className="flex gap-2">
        <Button type="submit" variant="primary" size="sm" disabled={mutation.isPending}>
          {mutation.isPending ? "Đang lưu…" : submitLabel}
        </Button>
        <Button variant="ghost" size="sm" onClick={onCancel}>
          Hủy
        </Button>
      </div>
    </form>
  );
}

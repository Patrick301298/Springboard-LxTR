"use client";

import { useRouter } from "next/navigation";
import { useState, type SubmitEvent } from "react";
import { sendJson } from "@/lib/send-json";
import type { Board } from "@/types/board";

export function CreateBoardForm() {
  const router = useRouter();
  const [error, setError] = useState<string | null>(null);
  const [pending, setPending] = useState(false);

  async function handleSubmit(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    setPending(true);
    setError(null);

    const result = await sendJson<Board>("POST", "/api/boards", { name: new FormData(form).get("name") });
    setPending(false);

    if (!result.ok) {
      setError(result.problem.errors?.Name?.join(" ") ?? result.problem.detail ?? "Không tạo được board.");
      return;
    }

    // Next giữ lại state của trang này khi chuyển đi, nên phải tự dọn form.
    form.reset();
    router.push(`/boards/${result.data.id}`);
  }

  return (
    <form method="post" onSubmit={handleSubmit} className="flex flex-col gap-2">
      <div className="flex gap-2">
        <input
          name="name"
          required
          maxLength={100}
          placeholder="Tên board mới"
          aria-label="Tên board mới"
          aria-invalid={error ? true : undefined}
          aria-describedby={error ? "create-board-error" : undefined}
          className="w-full max-w-xs rounded-md border border-current/20 bg-transparent px-3 py-2"
        />
        <button
          type="submit"
          disabled={pending}
          className="shrink-0 rounded-md bg-foreground px-4 py-2 font-medium text-background hover:opacity-90 disabled:opacity-50"
        >
          {pending ? "Đang tạo…" : "Tạo board"}
        </button>
      </div>
      {error && (
        <p id="create-board-error" role="alert" className="text-sm text-red-600 dark:text-red-400">
          {error}
        </p>
      )}
    </form>
  );
}

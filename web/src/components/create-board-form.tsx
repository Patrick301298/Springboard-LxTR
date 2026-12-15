"use client";

import { useMutation } from "@tanstack/react-query";
import { useRouter } from "next/navigation";
import type { SubmitEvent } from "react";
import { ErrorText } from "@/components/error-text";
import { requestApi } from "@/lib/api-client";
import type { Board } from "@/types/board";

export function CreateBoardForm() {
  const router = useRouter();
  const createBoard = useMutation({
    mutationFn: (name: string) => requestApi<Board>("POST", "/api/boards", { name }),
  });

  function handleSubmit(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    createBoard.mutate(String(new FormData(form).get("name")), {
      onSuccess: (board) => {
        // Next giữ lại state của trang này khi chuyển đi, nên phải tự dọn form.
        form.reset();
        router.push(`/boards/${board.id}`);
      },
    });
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
          aria-invalid={createBoard.isError || undefined}
          aria-describedby={createBoard.isError ? "create-board-error" : undefined}
          className="w-full max-w-xs rounded-md border border-current/20 bg-transparent px-3 py-2"
        />
        <button
          type="submit"
          disabled={createBoard.isPending}
          className="shrink-0 rounded-md bg-foreground px-4 py-2 font-medium text-background hover:opacity-90 disabled:opacity-50"
        >
          {createBoard.isPending ? "Đang tạo…" : "Tạo board"}
        </button>
      </div>
      <ErrorText id="create-board-error" error={createBoard.error} />
    </form>
  );
}

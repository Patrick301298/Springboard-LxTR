"use client";

import { useMutation } from "@tanstack/react-query";
import { useRouter } from "next/navigation";
import type { SubmitEvent } from "react";
import { Button } from "@/components/button";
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
    <form method="post" onSubmit={handleSubmit} className="flex w-full max-w-md flex-col gap-2">
      <div className="flex gap-2">
        <input
          name="name"
          required
          maxLength={100}
          placeholder="Tên board mới"
          aria-label="Tên board mới"
          aria-invalid={createBoard.isError || undefined}
          aria-describedby={createBoard.isError ? "create-board-error" : undefined}
          className="field min-w-0 flex-1"
        />
        <Button type="submit" variant="primary" icon="plus" disabled={createBoard.isPending}>
          {createBoard.isPending ? "Đang tạo…" : "Tạo board"}
        </Button>
      </div>
      <ErrorText id="create-board-error" error={createBoard.error} />
    </form>
  );
}

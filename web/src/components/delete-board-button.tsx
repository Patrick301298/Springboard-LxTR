"use client";

import { useMutation } from "@tanstack/react-query";
import { useRouter } from "next/navigation";
import { ErrorText } from "@/components/error-text";
import { requestApi } from "@/lib/api-client";
import type { Board } from "@/types/board";

export function DeleteBoardButton({ board }: { board: Board }) {
  const router = useRouter();
  const deleteBoard = useMutation({
    mutationFn: () => requestApi<void>("DELETE", `/api/boards/${board.id}`),
    onSuccess: () => {
      // replace thay vì push: bấm Back không quay lại board đã xóa.
      router.replace("/boards");
      // Bỏ các trang Next đã giữ trong bộ nhớ, để danh sách không còn board này.
      router.refresh();
    },
  });

  function handleClick() {
    const message = `Xóa board "${board.name}"? Mọi list và card bên trong sẽ mất với tất cả thành viên, không khôi phục được.`;
    if (window.confirm(message)) deleteBoard.mutate();
  }

  return (
    <div className="flex flex-col items-end gap-1">
      <button
        type="button"
        onClick={handleClick}
        // Xóa xong vẫn khóa nút cho tới khi chuyển trang.
        disabled={deleteBoard.isPending || deleteBoard.isSuccess}
        className="rounded-md px-3 py-1.5 text-sm font-medium text-red-600 hover:bg-red-600/10 disabled:opacity-50 dark:text-red-400"
      >
        {deleteBoard.isPending ? "Đang xóa…" : "Xóa board"}
      </button>
      <ErrorText error={deleteBoard.error} />
    </div>
  );
}

"use client";

import { useMutation } from "@tanstack/react-query";
import { useRouter } from "next/navigation";
import { useState } from "react";
import { Button } from "@/components/button";
import { ConfirmDelete } from "@/components/confirm-delete";
import { requestApi } from "@/lib/api-client";
import type { Board } from "@/types/board";

export function DeleteBoardButton({ board }: { board: Board }) {
  const router = useRouter();
  const [confirming, setConfirming] = useState(false);
  const deleteBoard = useMutation({
    mutationFn: () => requestApi<void>("DELETE", `/api/boards/${board.id}`),
    onSuccess: () => {
      // replace thay vì push: bấm Back không quay lại board đã xóa.
      router.replace("/boards");
      // Bỏ các trang Next đã giữ trong bộ nhớ, để danh sách không còn board này.
      router.refresh();
    },
  });

  return (
    <>
      <Button
        variant="onBoard"
        size="sm"
        icon="trash"
        onClick={() => setConfirming(true)}
        // Xóa xong vẫn khóa nút cho tới khi chuyển trang.
        disabled={deleteBoard.isPending || deleteBoard.isSuccess}
      >
        Xóa board
      </Button>
      {confirming && (
        <ConfirmDelete
          mutation={deleteBoard}
          title={`Xóa board "${board.name}"?`}
          confirmLabel="Xóa board"
          onClose={() => setConfirming(false)}
        >
          Mọi list và card bên trong sẽ mất với tất cả thành viên. Không khôi phục được.
        </ConfirmDelete>
      )}
    </>
  );
}

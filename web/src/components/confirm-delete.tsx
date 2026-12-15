"use client";

import type { UseMutationResult } from "@tanstack/react-query";
import { useId, useState, type ReactNode } from "react";
import { Button } from "@/components/button";
import { ErrorText } from "@/components/error-text";
import { Modal } from "@/components/modal";

interface ConfirmDeleteProps {
  mutation: UseMutationResult<void, Error, void>;
  title: string;
  confirmLabel: string;
  onClose: () => void;
  /** Mặc định chỉ đóng hộp thoại này. */
  onDeleted?: () => void;
  /** Nói rõ sẽ mất những gì. */
  children: ReactNode;
}

/** Hỏi lại trước khi xóa. Ở nguyên cho tới khi xóa xong, nên lỗi hiện ngay tại đây. */
export function ConfirmDelete({
  mutation,
  title,
  confirmLabel,
  onClose,
  onDeleted = onClose,
  children,
}: ConfirmDeleteProps) {
  const descriptionId = useId();
  // Không dùng mutation.isPending: nó đổi trễ một nhịp, bấm đúp nhanh sẽ gửi hai request.
  const [deleting, setDeleting] = useState(false);

  function handleDelete() {
    setDeleting(true);
    mutation.mutate(undefined, { onSuccess: onDeleted, onError: () => setDeleting(false) });
  }

  function handleClose() {
    // Để lần mở sau không còn lỗi cũ.
    mutation.reset();
    onClose();
  }

  return (
    <Modal
      label={title}
      size="sm"
      role="alertdialog"
      describedBy={descriptionId}
      locked={deleting}
      onClose={handleClose}
    >
      <h2 className="text-lg font-bold wrap-anywhere">{title}</h2>
      <p id={descriptionId} className="mt-2 mb-4 text-sm text-muted wrap-anywhere">
        {children}
      </p>
      <ErrorText error={mutation.error} />
      <div className="mt-6 flex justify-end gap-2">
        {/* Đứng trước nên được focus khi mở: lỡ bấm Enter thì không mất gì.
            Đóng bằng close() để trình duyệt trả focus về nút đã mở hộp thoại. */}
        <Button onClick={(event) => event.currentTarget.closest("dialog")?.close()} disabled={deleting}>
          Hủy
        </Button>
        <Button
          variant="dangerSolid"
          onClick={handleDelete}
          disabled={deleting}
        >
          {deleting ? "Đang xóa…" : confirmLabel}
        </Button>
      </div>
    </Modal>
  );
}

"use client";

import { useEffect, useRef, type ReactNode } from "react";

const SIZES = { sm: "max-w-md", md: "max-w-lg", lg: "max-w-3xl" } as const;

interface ModalProps {
  label: string;
  size?: keyof typeof SIZES;
  role?: "dialog" | "alertdialog";
  describedBy?: string;
  /** Không cho đóng bằng phím Esc, khi đang có việc dở. */
  locked?: boolean;
  onClose: () => void;
  children: ReactNode;
}

/** Hiện ngay khi được render. Component cha ngừng render nó để đóng. */
export function Modal({ label, size = "md", role, describedBy, locked = false, onClose, children }: ModalProps) {
  const dialogRef = useRef<HTMLDialogElement>(null);

  // showModal() thay vì thuộc tính open: trình duyệt lo giữ focus bên trong, phím Esc và lớp nền.
  useEffect(() => dialogRef.current?.showModal(), []);

  return (
    <dialog
      ref={dialogRef}
      role={role}
      // React cho hai sự kiện này nổi lên component cha (DOM thì không). Không lọc thì đóng hộp thoại
      // bên trong sẽ đóng luôn cả hộp thoại bên ngoài.
      onClose={(event) => event.target === event.currentTarget && onClose()}
      onCancel={(event) => event.target === event.currentTarget && locked && event.preventDefault()}
      aria-label={label}
      aria-describedby={describedBy}
      className={`m-auto w-[calc(100%-2rem)] rounded-2xl bg-surface p-5 text-foreground shadow-2xl backdrop:bg-black/60 sm:p-7 ${SIZES[size]}`}
    >
      {children}
    </dialog>
  );
}

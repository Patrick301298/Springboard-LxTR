"use client";

import { useEffect, useRef, type ReactNode } from "react";

interface ModalProps {
  label: string;
  onClose: () => void;
  children: ReactNode;
}

/** Hiện ngay khi được render. Component cha ngừng render nó để đóng. */
export function Modal({ label, onClose, children }: ModalProps) {
  const dialogRef = useRef<HTMLDialogElement>(null);

  // showModal() thay vì thuộc tính open: trình duyệt lo giữ focus bên trong, phím Esc và lớp nền.
  useEffect(() => dialogRef.current?.showModal(), []);

  return (
    <dialog
      ref={dialogRef}
      onClose={onClose}
      aria-label={label}
      className="m-auto w-full max-w-lg rounded-lg bg-background p-6 text-foreground shadow-xl backdrop:bg-black/50"
    >
      {children}
    </dialog>
  );
}

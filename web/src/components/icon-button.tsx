import type { ComponentProps } from "react";
import { Icon, type IconName } from "@/components/icon";

interface IconButtonProps extends Omit<ComponentProps<"button">, "children"> {
  icon: IconName;
  /** Bắt buộc, vì nút không có chữ. */
  "aria-label": string;
}

export function IconButton({ icon, className = "", ...props }: IconButtonProps) {
  return (
    <button
      type="button"
      title={props["aria-label"]}
      className={`inline-flex size-8 shrink-0 items-center justify-center rounded-md opacity-70 transition hover:bg-current/10 hover:opacity-100 disabled:opacity-40 ${className}`}
      {...props}
    >
      <Icon name={icon} />
    </button>
  );
}

import type { ComponentProps } from "react";
import { Icon, type IconName } from "@/components/icon";

const VARIANTS = {
  primary: "bg-primary text-primary-foreground hover:opacity-90",
  secondary: "border border-line hover:bg-current/5",
  ghost: "hover:bg-current/10",
  danger: "text-danger hover:bg-danger/10",
  /** Bước xóa cuối cùng, trong hộp thoại xác nhận. */
  dangerSolid: "bg-danger text-background hover:opacity-90",
  /** Đặt trên nền màu của board. */
  onBoard: "border border-line bg-surface hover:border-current/40",
} as const;

const SIZES = {
  sm: "px-3 py-1.5 text-sm",
  md: "px-4 py-2 text-sm",
  lg: "px-4 py-2.5",
} as const;

interface ButtonProps extends ComponentProps<"button"> {
  variant?: keyof typeof VARIANTS;
  size?: keyof typeof SIZES;
  icon?: IconName;
}

export function Button({
  variant = "secondary",
  size = "md",
  icon,
  type = "button",
  className = "",
  children,
  ...props
}: ButtonProps) {
  return (
    <button
      type={type}
      className={`inline-flex shrink-0 items-center justify-center gap-1.5 rounded-lg font-medium transition-colors disabled:opacity-50 ${VARIANTS[variant]} ${SIZES[size]} ${className}`}
      {...props}
    >
      {icon && <Icon name={icon} />}
      {children}
    </button>
  );
}

import { colorOf } from "@/lib/board-color";
import { initials } from "@/lib/initials";

interface AvatarProps {
  userId: string;
  name: string;
  className?: string;
}

/** Chỉ là hình. Nơi dùng phải hiện tên bằng chữ, hoặc thêm chữ cho trình đọc màn hình. */
export function Avatar({ userId, name, className = "size-8 text-xs" }: AvatarProps) {
  return (
    <span
      aria-hidden
      style={{ backgroundColor: colorOf(userId) }}
      className={`flex shrink-0 items-center justify-center rounded-full font-semibold text-white ${className}`}
    >
      {initials(name)}
    </span>
  );
}

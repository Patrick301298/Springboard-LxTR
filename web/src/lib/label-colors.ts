import type { LabelColor } from "@/types/board";

/** Viết đủ tên class: Tailwind quét mã nguồn, không thấy được class ghép lúc chạy như `bg-${color}-100`. */
export const LABEL_COLORS: Record<LabelColor, { name: string; className: string }> = {
  gray: { name: "Xám", className: "bg-gray-200 text-gray-800 dark:bg-gray-700 dark:text-gray-100" },
  red: { name: "Đỏ", className: "bg-red-100 text-red-800 dark:bg-red-900 dark:text-red-100" },
  orange: { name: "Cam", className: "bg-orange-100 text-orange-800 dark:bg-orange-900 dark:text-orange-100" },
  yellow: { name: "Vàng", className: "bg-yellow-100 text-yellow-800 dark:bg-yellow-900 dark:text-yellow-100" },
  green: { name: "Xanh lá", className: "bg-green-100 text-green-800 dark:bg-green-900 dark:text-green-100" },
  blue: { name: "Xanh dương", className: "bg-blue-100 text-blue-800 dark:bg-blue-900 dark:text-blue-100" },
  purple: { name: "Tím", className: "bg-purple-100 text-purple-800 dark:bg-purple-900 dark:text-purple-100" },
  pink: { name: "Hồng", className: "bg-pink-100 text-pink-800 dark:bg-pink-900 dark:text-pink-100" },
};

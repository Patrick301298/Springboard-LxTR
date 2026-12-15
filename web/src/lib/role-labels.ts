import type { BoardRole } from "@/types/board";

export const ROLE_LABELS: Record<BoardRole, string> = {
  owner: "Chủ board",
  editor: "Được sửa",
  viewer: "Chỉ xem",
};

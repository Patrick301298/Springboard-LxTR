import { useSyncExternalStore } from "react";
import { toDateString } from "@/lib/due-date";

const subscribe = () => () => {};

/**
 * Ngày hôm nay theo máy người xem. Là `null` khi render trên server, vì server có thể ở múi giờ khác
 * và HTML hai bên phải khớp nhau.
 */
export const useToday = () =>
  useSyncExternalStore<string | null>(subscribe, () => toDateString(new Date()), () => null);

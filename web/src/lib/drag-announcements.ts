import type { Announcements, ScreenReaderInstructions, UniqueIdentifier } from "@dnd-kit/core";
import type { BoardList } from "@/types/board";

export const dragInstructions: ScreenReaderInstructions = {
  draggable:
    "Nhấn Enter để mở card. Nhấn phím cách để nhấc card, dùng phím mũi tên để di chuyển, nhấn phím cách lần nữa để thả, hoặc Esc để hủy.",
};

/** Câu cho trình đọc màn hình. Mặc định của dnd-kit là tiếng Anh và đọc id thay vì tên. */
export function dragAnnouncements(lists: BoardList[]): Announcements {
  const nameOf = (id: UniqueIdentifier) =>
    lists.find((list) => list.id === id)?.name ??
    lists.flatMap((list) => list.cards).find((card) => card.id === id)?.title ??
    "";

  return {
    onDragStart: ({ active }) => `Đã nhấc card ${nameOf(active.id)}.`,
    onDragOver: ({ active, over }) =>
      over ? `Card ${nameOf(active.id)} đang ở chỗ ${nameOf(over.id)}.` : "Card đang ở ngoài các list.",
    onDragEnd: ({ active, over }) =>
      over ? `Đã thả card ${nameOf(active.id)} vào chỗ ${nameOf(over.id)}.` : "Đã hủy, card về chỗ cũ.",
    onDragCancel: () => "Đã hủy, card về chỗ cũ.",
  };
}

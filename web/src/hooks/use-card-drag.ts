import type { Active, DragEndEvent, DragOverEvent, DragStartEvent, Over } from "@dnd-kit/core";
import { useState } from "react";
import { findCardPlace, findDropPlace, moveCard, type CardMove } from "@/lib/move-card";
import type { BoardList } from "@/types/board";

/**
 * State của một lần kéo. Chỉ nhớ card đang đứng tạm ở đâu, còn danh sách để hiển thị thì tính ra từ
 * `lists`, nên không có bản sao nào của board phải giữ đồng bộ.
 */
export function useCardDrag(lists: BoardList[], onMove: (move: CardMove) => void) {
  const [cardId, setCardId] = useState<string | null>(null);
  const [preview, setPreview] = useState<CardMove | null>(null);
  const shownLists = preview ? moveCard(lists, preview) : lists;

  function reset() {
    setCardId(null);
    setPreview(null);
  }

  function dropPlace(active: Active, over: Over) {
    return findDropPlace(shownLists, String(active.id), String(over.id), isBelow(active, over));
  }

  return {
    shownLists,
    activeCard: shownLists.flatMap((list) => list.cards).find((card) => card.id === cardId),

    onDragStart: ({ active }: DragStartEvent) => setCardId(String(active.id)),

    // Chỉ chuyển card khi nó sang list khác. Trong cùng list, SortableContext tự dịch các card bằng
    // CSS transform, đổi thêm thứ tự ở đây sẽ làm chúng nhảy hai lần.
    onDragOver({ active, over }: DragOverEvent) {
      const place = over && dropPlace(active, over);
      if (!place || place.listId === findCardPlace(shownLists, String(active.id))?.listId) return;
      setPreview({ cardId: String(active.id), ...place });
    },

    onDragEnd({ active, over }: DragEndEvent) {
      reset();
      const place = over && dropPlace(active, over);
      if (!place) return;

      // So với board trước khi kéo chứ không phải bản đang hiển thị, vì card có thể đã được chuyển tạm.
      const origin = findCardPlace(lists, String(active.id));
      if (place.listId === origin?.listId && place.previousCardId === origin.previousCardId) return;
      onMove({ cardId: String(active.id), ...place });
    },

    onDragCancel: reset,
  };
}

/** Tâm của card đang kéo có nằm dưới tâm của thứ nó đè lên không. */
function isBelow(active: Active, over: Over): boolean {
  const dragged = active.rect.current.translated;
  return dragged !== null && dragged.top + dragged.height / 2 > over.rect.top + over.rect.height / 2;
}

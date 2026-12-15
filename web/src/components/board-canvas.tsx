"use client";

import {
  DndContext,
  DragOverlay,
  KeyboardCode,
  KeyboardSensor,
  MouseSensor,
  TouchSensor,
  useSensor,
  useSensors,
} from "@dnd-kit/core";
import { sortableKeyboardCoordinates } from "@dnd-kit/sortable";
import { AddList } from "@/components/add-list";
import { BoardError } from "@/components/board-error";
import { CardFace } from "@/components/card-face";
import { ListColumn } from "@/components/list-column";
import { useCardDrag } from "@/hooks/use-card-drag";
import { useMoveCard } from "@/hooks/use-move-card";
import { cardCollision } from "@/lib/card-collision";
import { dragAnnouncements, dragInstructions } from "@/lib/drag-announcements";
import type { BoardList, Label } from "@/types/board";

interface BoardCanvasProps {
  boardId: string;
  lists: BoardList[];
  labels: Label[];
  canEdit: boolean;
}

export function BoardCanvas({ boardId, lists: serverLists, labels, canEdit }: BoardCanvasProps) {
  const { lists, move, error } = useMoveCard(boardId, serverLists);
  const { shownLists, activeCard, ...handlers } = useCardDrag(lists, move);

  const sensors = useSensors(
    // Phải rê 5px mới tính là kéo, để bấm vào card vẫn mở được chi tiết.
    useSensor(MouseSensor, { activationConstraint: { distance: 5 } }),
    // Trên điện thoại phải giữ một lúc, để vuốt vẫn là cuộn trang.
    useSensor(TouchSensor, { activationConstraint: { delay: 200, tolerance: 5 } }),
    // Mặc định Enter cũng nhấc card, nhưng ở đây Enter dùng để mở card.
    useSensor(KeyboardSensor, {
      coordinateGetter: sortableKeyboardCoordinates,
      keyboardCodes: {
        start: [KeyboardCode.Space],
        cancel: [KeyboardCode.Esc],
        end: [KeyboardCode.Space, KeyboardCode.Enter],
      },
    }),
  );

  return (
    <>
      <BoardError error={error} />
      {/* id cố định: nếu để dnd-kit tự sinh thì server và trình duyệt ra hai id khác nhau. */}
      <DndContext
        id="board"
        sensors={sensors}
        collisionDetection={cardCollision}
        accessibility={{
          announcements: dragAnnouncements(shownLists),
          screenReaderInstructions: dragInstructions,
        }}
        {...handlers}
      >
        {/* relative: giữ chữ sr-only (position: absolute) trong vùng cuộn, nếu không cả trang sẽ cuộn ngang.
            Lề âm để cột trượt sát mép màn hình. */}
        <div className="relative -mx-4 flex flex-1 gap-4 overflow-x-auto px-4 pb-4 sm:-mx-6 sm:px-6">
          {shownLists.map((list) => (
            <ListColumn key={list.id} boardId={boardId} list={list} labels={labels} canEdit={canEdit} />
          ))}
          {canEdit && <AddList boardId={boardId} />}
        </div>
        {/* Bản sao bay theo con trỏ, nằm ngoài cột nên không bị vùng cuộn cắt mất. */}
        <DragOverlay dropAnimation={null}>
          {activeCard && <CardFace card={activeCard} labels={labels} lifted />}
        </DragOverlay>
      </DndContext>
    </>
  );
}

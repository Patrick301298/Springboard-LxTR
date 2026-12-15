"use client";

import { useDroppable } from "@dnd-kit/core";
import { SortableContext, verticalListSortingStrategy } from "@dnd-kit/sortable";
import { AddCard } from "@/components/add-card";
import { CardItem } from "@/components/card-item";
import { ListHeader } from "@/components/list-header";
import type { DropData } from "@/lib/card-collision";
import type { BoardList, Label } from "@/types/board";

interface ListColumnProps {
  boardId: string;
  list: BoardList;
  labels: Label[];
  canEdit: boolean;
}

export function ListColumn({ boardId, list, labels, canEdit }: ListColumnProps) {
  const { setNodeRef } = useDroppable({ id: list.id, data: { type: "list" } satisfies DropData, disabled: !canEdit });

  return (
    // Vùng thả cao hết board, nên thả vào khoảng trống dưới một list ngắn vẫn được.
    <div ref={setNodeRef} className="w-72 shrink-0">
      <section aria-label={list.name} className="flex flex-col gap-3 rounded-xl bg-sunken p-3 text-foreground shadow-sm">
        <ListHeader boardId={boardId} list={list} canEdit={canEdit} />
        <SortableContext items={list.cards} strategy={verticalListSortingStrategy}>
          {list.cards.length > 0 && (
            <ul className="flex flex-col gap-2">
              {list.cards.map((card) => (
                <CardItem key={card.id} boardId={boardId} card={card} labels={labels} canEdit={canEdit} />
              ))}
            </ul>
          )}
        </SortableContext>
        {canEdit && <AddCard boardId={boardId} listId={list.id} />}
      </section>
    </div>
  );
}

import { AddCard } from "@/components/add-card";
import { CardItem } from "@/components/card-item";
import { ListHeader } from "@/components/list-header";
import type { BoardList } from "@/types/board";

interface ListColumnProps {
  boardId: string;
  list: BoardList;
  canEdit: boolean;
}

export function ListColumn({ boardId, list, canEdit }: ListColumnProps) {
  return (
    <section aria-label={list.name} className="flex w-72 shrink-0 flex-col gap-3 rounded-lg bg-current/5 p-3">
      <ListHeader boardId={boardId} list={list} canEdit={canEdit} />
      {list.cards.length > 0 && (
        <ul className="flex flex-col gap-2">
          {list.cards.map((card) => (
            <li key={card.id}>
              <CardItem boardId={boardId} card={card} canEdit={canEdit} />
            </li>
          ))}
        </ul>
      )}
      {canEdit && <AddCard boardId={boardId} listId={list.id} />}
    </section>
  );
}

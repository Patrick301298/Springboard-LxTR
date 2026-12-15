import type { BoardList } from "@/types/board";

export function ListColumn({ list }: { list: BoardList }) {
  return (
    <section aria-label={list.name} className="w-72 shrink-0 rounded-lg bg-current/5 p-3">
      <h2 className="mb-3 flex items-baseline justify-between gap-2 font-medium">
        <span className="wrap-anywhere">{list.name}</span>
        <span className="text-sm font-normal opacity-70">{list.cards.length}</span>
      </h2>
      <ul className="flex flex-col gap-2">
        {list.cards.map((card) => (
          <li key={card.id} className="rounded-md border border-current/10 bg-background p-3 text-sm shadow-xs">
            <p className="wrap-anywhere">{card.title}</p>
            {card.description && (
              <p className="mt-1 line-clamp-2 opacity-70 wrap-anywhere">{card.description}</p>
            )}
          </li>
        ))}
      </ul>
    </section>
  );
}

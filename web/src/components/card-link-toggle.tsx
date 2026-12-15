"use client";

import type { ReactNode } from "react";
import { ErrorText } from "@/components/error-text";
import { useCardLink, type CardLink } from "@/hooks/use-board-mutation";

interface CardLinkToggleProps {
  boardId: string;
  cardId: string;
  link: CardLink;
  linked: boolean;
  children: ReactNode;
}

/** Ô chọn để gắn hoặc gỡ một label hay một người. Lưu ngay khi bấm. */
export function CardLinkToggle({ boardId, cardId, link, linked, children }: CardLinkToggleProps) {
  const setLinked = useCardLink(boardId, cardId, link);

  return (
    <div className="min-w-0">
      <label className="flex items-center gap-2 text-sm">
        <input
          type="checkbox"
          // Trong lúc lưu thì hiện lựa chọn mới, không nhảy về cái cũ.
          checked={setLinked.isPending ? setLinked.variables : linked}
          onChange={(event) => !setLinked.isPending && setLinked.mutate(event.target.checked)}
        />
        {children}
      </label>
      <ErrorText error={setLinked.error} />
    </div>
  );
}

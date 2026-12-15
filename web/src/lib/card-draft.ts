import type { Card } from "@/types/board";

/** Nội dung trong form: ô trống là chuỗi rỗng, còn API dùng `null`. */
export interface CardDraft {
  title: string;
  description: string;
  dueDate: string;
}

const FIELDS = ["title", "description", "dueDate"] as const;

export const toDraft = (card: Card): CardDraft => ({
  title: card.title,
  description: card.description ?? "",
  dueDate: card.dueDate ?? "",
});

/** Những ô trong `draft` khác với `base`. */
export function changedFields(base: CardDraft, draft: Partial<CardDraft>): Partial<CardDraft> {
  return Object.fromEntries(
    FIELDS.filter((field) => draft[field] !== undefined && draft[field] !== base[field]).map((field) => [
      field,
      draft[field],
    ]),
  );
}

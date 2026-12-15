import type { BoardList } from "@/types/board";

/** Chỗ đứng của một card: trong list nào, ngay sau card nào (`null` là đầu list). */
export interface CardPlace {
  listId: string;
  previousCardId: string | null;
}

export interface CardMove extends CardPlace {
  cardId: string;
}

export function findCardPlace(lists: BoardList[], cardId: string): CardPlace | null {
  for (const list of lists) {
    const index = list.cards.findIndex((card) => card.id === cardId);
    if (index >= 0) return { listId: list.id, previousCardId: list.cards[index - 1]?.id ?? null };
  }
  return null;
}

/**
 * Trả về board sau khi di chuyển card, không sửa dữ liệu đầu vào.
 * Giữ nguyên board nếu card, list đích hoặc card làm mốc không còn (ví dụ vừa bị người khác xóa).
 */
export function moveCard(lists: BoardList[], { cardId, listId, previousCardId }: CardMove): BoardList[] {
  const card = lists.flatMap((list) => list.cards).find((item) => item.id === cardId);
  const target = lists.find((list) => list.id === listId);
  if (!card || !target) return lists;

  const others = target.cards.filter((item) => item.id !== cardId);
  // Không có mốc thì findIndex trả -1, cộng 1 thành 0.
  const index = others.findIndex((item) => item.id === previousCardId) + 1;
  if (previousCardId !== null && index === 0) return lists;

  return lists.map((list) => {
    if (list.id === listId) return { ...list, cards: others.toSpliced(index, 0, { ...card, listId }) };
    // Giữ nguyên object của list không liên quan để React khỏi render lại.
    if (list.id === card.listId) return { ...list, cards: list.cards.filter((item) => item.id !== cardId) };
    return list;
  });
}

/**
 * Chỗ card sẽ đứng khi thả lên `overId` (một card khác, hoặc một list).
 *
 * Trong cùng list, card chiếm chỗ của card bị đè và đẩy nó về phía card vừa rời đi, giống cách
 * dnd-kit vẽ lúc kéo. Sang list khác thì `below` cho biết đứng trên hay dưới card bị đè.
 */
export function findDropPlace(
  lists: BoardList[],
  cardId: string,
  overId: string,
  below: boolean,
): CardPlace | null {
  const current = findCardPlace(lists, cardId);
  if (!current) return null;
  if (overId === cardId || overId === current.listId) return current;

  const overList = lists.find((list) => list.id === overId);
  if (overList) return { listId: overId, previousCardId: overList.cards.at(-1)?.id ?? null };

  const target = lists.find((list) => list.cards.some((card) => card.id === overId));
  if (!target) return null;

  const overIndex = target.cards.findIndex((card) => card.id === overId);
  const cardIndex = target.cards.findIndex((card) => card.id === cardId);
  const after = cardIndex >= 0 ? cardIndex < overIndex : below;
  return { listId: target.id, previousCardId: after ? overId : target.cards[overIndex - 1]?.id ?? null };
}

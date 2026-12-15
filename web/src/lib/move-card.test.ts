import assert from "node:assert/strict";
import { test } from "node:test";
import type { BoardList } from "@/types/board";
import { findCardPlace, findDropPlace, moveCard } from "./move-card.ts";

/** board("AB", "C") là list "0" có card A, B và list "1" có card C. */
const board = (...lists: string[]): BoardList[] =>
  lists.map((titles, index) => ({
    id: String(index),
    name: `List ${index}`,
    position: String(index),
    cards: [...titles].map((id) => ({
      id,
      listId: String(index),
      title: id,
      description: null,
      position: id,
      dueDate: null,
      version: 1,
      assignees: [],
      labelIds: [],
    })),
  }));

const show = (lists: BoardList[]) => lists.map((list) => list.cards.map((card) => card.id).join(""));

/** Thả card lên `over` rồi trả về board nhìn thấy được. */
function drop(lists: BoardList[], cardId: string, over: string, below = false) {
  const place = findDropPlace(lists, cardId, over, below);
  assert.ok(place);
  return show(moveCard(lists, { cardId, ...place }));
}

test("di chuyển trong cùng list", () => {
  const lists = board("ABCD");
  assert.deepEqual(show(moveCard(lists, { cardId: "C", listId: "0", previousCardId: null })), ["CABD"]);
  assert.deepEqual(show(moveCard(lists, { cardId: "A", listId: "0", previousCardId: "D" })), ["BCDA"]);
  assert.deepEqual(show(moveCard(lists, { cardId: "B", listId: "0", previousCardId: "A" })), ["ABCD"]);
  assert.deepEqual(show(lists), ["ABCD"], "không được sửa dữ liệu đầu vào");
});

test("di chuyển sang list khác thì đổi listId, list không liên quan giữ nguyên object", () => {
  const lists = board("AB", "C", "D");
  const moved = moveCard(lists, { cardId: "A", listId: "1", previousCardId: "C" });
  assert.deepEqual(show(moved), ["B", "CA", "D"]);
  assert.equal(moved[1].cards[1].listId, "1");
  assert.equal(moved[2], lists[2]);
});

test("giữ nguyên board khi card, list hoặc mốc không còn", () => {
  const lists = board("AB", "C");
  assert.equal(moveCard(lists, { cardId: "X", listId: "1", previousCardId: null }), lists);
  assert.equal(moveCard(lists, { cardId: "A", listId: "9", previousCardId: null }), lists);
  assert.equal(moveCard(lists, { cardId: "A", listId: "1", previousCardId: "B" }), lists);
});

test("tìm chỗ hiện tại của card", () => {
  const lists = board("AB", "");
  assert.deepEqual(findCardPlace(lists, "A"), { listId: "0", previousCardId: null });
  assert.deepEqual(findCardPlace(lists, "B"), { listId: "0", previousCardId: "A" });
  assert.equal(findCardPlace(lists, "X"), null);
});

test("thả trong cùng list: chiếm chỗ của card bị đè", () => {
  const lists = board("ABCD");
  assert.deepEqual(drop(lists, "A", "C"), ["BCAD"]);
  assert.deepEqual(drop(lists, "D", "B"), ["ADBC"]);
  assert.deepEqual(drop(lists, "C", "A"), ["CABD"]);
  assert.deepEqual(drop(lists, "A", "B"), ["BACD"]);
  assert.deepEqual(drop(lists, "B", "B"), ["ABCD"]);
  assert.deepEqual(drop(lists, "B", "0"), ["ABCD"]);
});

test("thả sang list khác: trên hoặc dưới card bị đè, list trống, cuối list", () => {
  const lists = board("AB", "CD", "");
  assert.deepEqual(drop(lists, "A", "C"), ["B", "ACD", ""]);
  assert.deepEqual(drop(lists, "A", "C", true), ["B", "CAD", ""]);
  assert.deepEqual(drop(lists, "A", "D", true), ["B", "CDA", ""]);
  assert.deepEqual(drop(lists, "A", "1"), ["B", "CDA", ""]);
  assert.deepEqual(drop(lists, "A", "2"), ["B", "CD", "A"]);
});

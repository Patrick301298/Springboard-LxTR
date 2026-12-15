import assert from "node:assert/strict";
import { test } from "node:test";
import { changedFields, toDraft } from "./card-draft.ts";

const base = { title: "A", description: "", dueDate: "2026-12-31" };

test("chỉ giữ ô thật sự khác", () => {
  assert.deepEqual(changedFields(base, {}), {});
  assert.deepEqual(changedFields(base, { title: "B" }), { title: "B" });
  // Gõ rồi sửa về như cũ thì không tính là đã sửa.
  assert.deepEqual(changedFields(base, { title: "A", description: "" }), {});
});

test("xóa trắng một ô vẫn là thay đổi", () => {
  assert.deepEqual(changedFields(base, { dueDate: "" }), { dueDate: "" });
});

test("null từ API thành ô trống", () => {
  const card = {
    id: "1",
    listId: "1",
    title: "A",
    description: null,
    position: "000001",
    dueDate: null,
    version: 1,
    assignees: [],
    labelIds: [],
  };
  assert.deepEqual(toDraft(card), { title: "A", description: "", dueDate: "" });
});

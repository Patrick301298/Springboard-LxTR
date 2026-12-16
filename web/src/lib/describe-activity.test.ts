import assert from "node:assert/strict";
import { test } from "node:test";
import type { ActivityContent } from "../types/activity";
import { describeActivity } from "./describe-activity.ts";

type CardUpdate = Extract<ActivityContent, { type: "cardUpdated" }>["payload"];

const update: CardUpdate = {
  cardId: "1",
  card: "CV",
  newTitle: null,
  descriptionChanged: false,
  dueDateChanged: false,
  dueDate: null,
};

test("mô tả thay đổi bằng câu đọc được", () => {
  const cases: [ActivityContent, string][] = [
    [
      { type: "cardMoved", payload: { cardId: "1", card: "CV", from: "Cần làm", to: "Xong" } },
      "đã chuyển card “CV” từ “Cần làm” sang “Xong”",
    ],
    [{ type: "memberAdded", payload: { member: "An", role: "viewer" } }, "đã thêm An với quyền “Chỉ xem”"],
    [{ type: "labelUpdated", payload: { from: "Gấp", to: "Gấp" } }, "đã đổi màu label “Gấp”"],
    [{ type: "labelUpdated", payload: { from: "Gấp", to: "Rất gấp" } }, "đã sửa label “Gấp” thành “Rất gấp”"],
  ];
  for (const [activity, expected] of cases) assert.equal(describeActivity(activity), expected);
});

test("sửa card thì liệt kê đúng những gì đã đổi", () => {
  const describe = (change: Partial<CardUpdate>) =>
    describeActivity({ type: "cardUpdated", payload: { ...update, ...change } });

  assert.equal(describe({ newTitle: "CV mới" }), "đã sửa card “CV”: tiêu đề thành “CV mới”");
  assert.equal(describe({ dueDateChanged: true }), "đã sửa card “CV”: bỏ hạn");
  assert.equal(
    describe({ descriptionChanged: true, dueDateChanged: true, dueDate: "2026-12-31" }),
    "đã sửa card “CV”: mô tả, hạn thành 31/12/2026",
  );
});

test("loại chưa biết không làm hỏng danh sách", () => {
  const unknown = { type: "cardArchived", payload: {} } as unknown as ActivityContent;
  assert.equal(describeActivity(unknown), "đã thay đổi board");
});

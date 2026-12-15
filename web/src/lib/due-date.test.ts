import assert from "node:assert/strict";
import { test } from "node:test";
import { dueStatus, formatDueDate, toDateString } from "./due-date.ts";

test("định dạng ngày kiểu Việt Nam", () => {
  assert.equal(formatDueDate("2026-02-01"), "01/02/2026");
});

test("lấy ngày theo giờ máy, kể cả ngay sau nửa đêm", () => {
  assert.equal(toDateString(new Date(2026, 0, 5, 0, 1)), "2026-01-05");
  assert.equal(toDateString(new Date(2026, 11, 31, 23, 59)), "2026-12-31");
});

test("trạng thái hạn", () => {
  assert.equal(dueStatus("2026-12-14", "2026-12-15"), "overdue");
  assert.equal(dueStatus("2026-12-15", "2026-12-15"), "today");
  assert.equal(dueStatus("2027-01-01", "2026-12-15"), "upcoming");
});

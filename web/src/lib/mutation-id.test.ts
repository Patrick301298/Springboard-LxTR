import assert from "node:assert/strict";
import { test } from "node:test";
import { isOwnMutation, newMutationId } from "./mutation-id.ts";

test("chỉ nhận ra id do chính mình tạo", () => {
  const id = newMutationId();
  assert.ok(id);
  assert.equal(isOwnMutation(id), true);
  assert.equal(isOwnMutation(crypto.randomUUID()), false);
  assert.equal(isOwnMutation(null), false);
});

test("quên id cũ nhất khi có quá nhiều", () => {
  const first = newMutationId()!;
  const later = Array.from({ length: 100 }, () => newMutationId()!);
  assert.equal(isOwnMutation(first), false);
  assert.ok(later.every(isOwnMutation));
});

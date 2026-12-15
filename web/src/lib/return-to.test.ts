import assert from "node:assert/strict";
import { test } from "node:test";
import { returnPath, withReturnTo } from "./return-to.ts";

test("quay lại trang mời sau khi đăng nhập", () => {
  const url = new URL(withReturnTo("/login", "/join/aB3_-x"), "http://localhost");
  assert.equal(url.pathname, "/login");
  assert.equal(returnPath(url.searchParams.get("next")), "/join/aB3_-x");
});

test("không chuyển sang trang khác, kể cả khi link bị chế", () => {
  const bad = [
    null,
    "",
    "https://evil.example/join/a",
    "//evil.example",
    "/\\evil.example",
    "/join/../boards",
    "/join//evil.example",
    "/join/a?x=1",
    "/join/a\n",
    "javascript:alert(1)",
    "/boards/123",
  ];
  for (const next of bad) {
    assert.equal(returnPath(next), "/boards", String(next));
    assert.equal(withReturnTo("/login", next), "/login", String(next));
  }
});

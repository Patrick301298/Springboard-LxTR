import assert from "node:assert/strict";
import { test } from "node:test";
import { setTimeout as sleep } from "node:timers/promises";
import { coalesce } from "./coalesce.ts";

test("nhiều lời gọi trong lúc đang chạy chỉ thêm một lần chạy", async () => {
  let runs = 0;
  const call = coalesce(async () => {
    runs++;
    await sleep(10);
  });

  for (let i = 0; i < 5; i++) call();
  assert.equal(runs, 1);
  await sleep(50);
  assert.equal(runs, 2);

  call();
  await sleep(30);
  assert.equal(runs, 3);
});

test("chạy lỗi thì lần sau vẫn chạy được", async () => {
  let runs = 0;
  const call = coalesce(async () => {
    runs++;
    throw new Error("mất mạng");
  });

  call();
  await sleep(5);
  call();
  await sleep(5);
  assert.equal(runs, 2);
});

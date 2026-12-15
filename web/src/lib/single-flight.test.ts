import assert from "node:assert/strict";
import { test } from "node:test";
import { setTimeout as sleep } from "node:timers/promises";
import { singleFlight } from "./single-flight.ts";

test("gộp các lần gọi song song cùng key", async () => {
  let runs = 0;
  const call = singleFlight(async (key) => {
    runs++;
    await sleep(10);
    return `${key}-${runs}`;
  }, 50);

  const results = await Promise.all([call("a"), call("a"), call("a"), call("b")]);

  assert.equal(runs, 2);
  assert.equal(results[0], results[1]);
  assert.equal(results[0], results[2]);
  assert.notEqual(results[0], results[3]);
});

test("giữ kết quả trong thời gian chờ rồi mới gọi lại", async () => {
  let runs = 0;
  const call = singleFlight(async () => ++runs, 40);

  assert.equal(await call("a"), 1);
  assert.equal(await call("a"), 1);
  // Timer dọn dẹp dùng unref() nên test phải tự giữ process sống.
  await sleep(100);
  assert.equal(await call("a"), 2);
});

test("không giữ lại lần gọi thất bại", async () => {
  let runs = 0;
  const call = singleFlight(async () => {
    if (++runs === 1) throw new Error("mất mạng");
    return "ok";
  }, 1000);

  await assert.rejects(call("a"), /mất mạng/);
  assert.equal(await call("a"), "ok");
});

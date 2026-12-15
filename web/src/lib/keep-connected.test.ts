import assert from "node:assert/strict";
import { test } from "node:test";
import { keepConnected, retryDelay, type OpenConnection } from "./keep-connected.ts";

/** Chạy qua từng kết quả của `connect` rồi dừng. Trả về các trạng thái đã báo và số lần chờ. */
async function run(steps: (() => Promise<OpenConnection | null>)[]) {
  const controller = new AbortController();
  const statuses: boolean[] = [];
  const delays: number[] = [];
  let calls = 0;

  await keepConnected({
    connect: () => {
      const step = steps[calls++];
      if (calls === steps.length) controller.abort();
      return step();
    },
    onStatus: (online) => statuses.push(online),
    signal: controller.signal,
    wait: async (ms) => void delays.push(ms),
  });
  return { statuses, delays, calls };
}

const fail = () => Promise.reject(new Error("mất mạng"));
const dropped = async () => ({ closed: Promise.resolve() });

test("lần đầu thất bại vẫn thử lại, đứt thì kết nối lại", async () => {
  const { statuses, calls } = await run([fail, fail, dropped, dropped, fail]);
  assert.equal(calls, 5);
  assert.deepEqual(statuses, [false, false, true, false, true, false]);
});

test("kết nối được thì lần chờ sau tính lại từ đầu", async () => {
  const { delays } = await run([fail, fail, fail, fail, dropped, fail]);
  assert.ok(delays[3] >= 4000);
  assert.ok(delays[4] <= 1000);
});

test("không được phép thì thôi hẳn", async () => {
  const { statuses, calls } = await run([async () => null, fail]);
  assert.equal(calls, 1);
  assert.deepEqual(statuses, []);
});

test("thời gian chờ tăng dần và có trần", () => {
  assert.deepEqual([0, 1, 2, 3, 4, 50].map((n) => retryDelay(n, 1)), [1000, 2000, 4000, 8000, 15000, 15000]);
  assert.equal(retryDelay(0, 0), 500);
});

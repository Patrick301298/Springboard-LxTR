"use client";

import { useState, type SubmitEvent } from "react";
import { FormField } from "@/components/form-field";
import type { ProblemDetails } from "@/types/problem-details";

const CONNECTION_ERROR: ProblemDetails = { detail: "Không kết nối được, hãy thử lại." };

export function AuthForm({ mode }: { mode: "login" | "register" }) {
  const [problem, setProblem] = useState<ProblemDetails | null>(null);
  const [pending, setPending] = useState(false);
  const isRegister = mode === "register";

  async function handleSubmit(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault();
    const values = Object.fromEntries(new FormData(event.currentTarget));
    setPending(true);
    setProblem(null);

    const failure = await submit(mode, values);
    if (failure) {
      setProblem(failure);
      setPending(false);
      return;
    }

    // Tải lại hẳn trang thay vì router.push, để không dùng lại dữ liệu của phiên trước trong cache.
    // eslint-disable-next-line @next/next/no-location-assign-relative-destination
    window.location.assign("/boards");
  }

  return (
    // method="post": nếu bấm gửi trước khi JavaScript tải xong, mật khẩu không bị đưa lên URL.
    <form method="post" onSubmit={handleSubmit} className="flex flex-col gap-4">
      {isRegister && (
        <FormField
          label="Tên hiển thị"
          name="displayName"
          autoComplete="name"
          maxLength={100}
          errors={problem?.errors?.DisplayName}
        />
      )}
      <FormField
        label="Email"
        name="email"
        type="email"
        autoComplete="email"
        maxLength={254}
        errors={problem?.errors?.Email}
      />
      <FormField
        label="Mật khẩu"
        name="password"
        type="password"
        autoComplete={isRegister ? "new-password" : "current-password"}
        minLength={isRegister ? 8 : undefined}
        maxLength={128}
        errors={problem?.errors?.Password}
      />

      {problem && !problem.errors && (
        <p role="alert" className="text-sm text-red-600 dark:text-red-400">
          {problem.detail ?? "Có lỗi xảy ra, hãy thử lại."}
        </p>
      )}

      <button
        type="submit"
        disabled={pending}
        className="rounded-md bg-foreground px-4 py-2 font-medium text-background hover:opacity-90 disabled:opacity-50"
      >
        {pending ? "Đang xử lý…" : isRegister ? "Đăng ký" : "Đăng nhập"}
      </button>
    </form>
  );
}

/** Trả về `null` nếu thành công. */
async function submit(mode: "login" | "register", values: object): Promise<ProblemDetails | null> {
  try {
    const response = await fetch(`/api/auth/${mode}`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(values),
    });
    return response.ok ? null : await response.json();
  } catch {
    return CONNECTION_ERROR;
  }
}

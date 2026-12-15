"use client";

import { useState, type SubmitEvent } from "react";
import { Button } from "@/components/button";
import { ErrorText } from "@/components/error-text";
import { FormField } from "@/components/form-field";
import { ApiError, requestApi } from "@/lib/api-client";
import { returnPath } from "@/lib/return-to";
import type { User } from "@/types/auth";

export function AuthForm({ mode }: { mode: "login" | "register" }) {
  const [error, setError] = useState<ApiError | null>(null);
  const [pending, setPending] = useState(false);
  const isRegister = mode === "register";

  async function handleSubmit(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault();
    const values = Object.fromEntries(new FormData(event.currentTarget));
    setPending(true);
    setError(null);

    try {
      await requestApi<User>("POST", `/api/auth/${mode}`, values);
    } catch (failure) {
      setError(failure instanceof ApiError ? failure : new ApiError(0, {}));
      setPending(false);
      return;
    }

    // Tải lại hẳn trang thay vì router.push, để không dùng lại dữ liệu của phiên trước trong cache.
    window.location.assign(returnPath(new URLSearchParams(window.location.search).get("next")));
  }

  return (
    // method="post": nếu bấm gửi trước khi JavaScript tải xong, mật khẩu không bị đưa lên URL.
    <form method="post" onSubmit={handleSubmit} className="flex flex-col gap-5">
      {isRegister && (
        <FormField
          label="Tên hiển thị"
          name="displayName"
          autoComplete="name"
          maxLength={100}
          errors={error?.fieldErrors.DisplayName}
        />
      )}
      <FormField
        label="Email"
        name="email"
        type="email"
        autoComplete="email"
        maxLength={254}
        errors={error?.fieldErrors.Email}
      />
      <FormField
        label="Mật khẩu"
        name="password"
        type="password"
        autoComplete={isRegister ? "new-password" : "current-password"}
        minLength={isRegister ? 8 : undefined}
        hint={isRegister ? "Ít nhất 8 ký tự." : undefined}
        maxLength={128}
        errors={error?.fieldErrors.Password}
      />

      {/* Lỗi theo field đã hiện ngay dưới từng ô. */}
      {error && Object.keys(error.fieldErrors).length === 0 && <ErrorText error={error} />}

      <Button type="submit" variant="primary" size="lg" disabled={pending} className="mt-1">
        {pending ? "Đang xử lý…" : isRegister ? "Đăng ký" : "Đăng nhập"}
      </Button>
    </form>
  );
}

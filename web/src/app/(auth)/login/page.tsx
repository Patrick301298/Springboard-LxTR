import type { Metadata } from "next";
import { AuthForm } from "@/components/auth-form";
import { AuthSwitchLink } from "@/components/auth-switch-link";

export const metadata: Metadata = { title: "Đăng nhập" };

export default function LoginPage() {
  return (
    <>
      <h1 className="text-3xl font-bold">Đăng nhập</h1>
      <p className="mt-2 mb-8 text-muted">Tiếp tục với các board của bạn.</p>
      <AuthForm mode="login" />
      <p className="mt-8 text-sm text-muted">
        Chưa có tài khoản?{" "}
        <AuthSwitchLink href="/register">Đăng ký</AuthSwitchLink>
      </p>
    </>
  );
}

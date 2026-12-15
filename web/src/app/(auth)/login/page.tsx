import type { Metadata } from "next";
import Link from "next/link";
import { AuthForm } from "@/components/auth-form";

export const metadata: Metadata = { title: "Đăng nhập" };

export default function LoginPage() {
  return (
    <>
      <h1 className="mb-6 text-2xl font-semibold">Đăng nhập</h1>
      <AuthForm mode="login" />
      <p className="mt-6 text-sm">
        Chưa có tài khoản?{" "}
        <Link href="/register" className="font-medium underline">
          Đăng ký
        </Link>
      </p>
    </>
  );
}

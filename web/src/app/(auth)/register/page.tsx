import type { Metadata } from "next";
import Link from "next/link";
import { AuthForm } from "@/components/auth-form";

export const metadata: Metadata = { title: "Đăng ký" };

export default function RegisterPage() {
  return (
    <>
      <h1 className="text-3xl font-bold">Tạo tài khoản</h1>
      <p className="mt-2 mb-8 text-muted">Đăng ký xong là tạo được board đầu tiên ngay.</p>
      <AuthForm mode="register" />
      <p className="mt-8 text-sm text-muted">
        Đã có tài khoản?{" "}
        <Link href="/login" className="font-semibold text-primary hover:underline">
          Đăng nhập
        </Link>
      </p>
    </>
  );
}

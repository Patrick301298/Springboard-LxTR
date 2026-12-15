import type { Metadata } from "next";
import Link from "next/link";
import { AuthForm } from "@/components/auth-form";

export const metadata: Metadata = { title: "Đăng ký" };

export default function RegisterPage() {
  return (
    <>
      <h1 className="mb-6 text-2xl font-semibold">Đăng ký</h1>
      <AuthForm mode="register" />
      <p className="mt-6 text-sm">
        Đã có tài khoản?{" "}
        <Link href="/login" className="font-medium underline">
          Đăng nhập
        </Link>
      </p>
    </>
  );
}

import { redirect } from "next/navigation";
import { Suspense, type ReactNode } from "react";
import { AuthArtwork } from "@/components/auth-artwork";
import { Logo } from "@/components/logo";
import { getCurrentUser } from "@/lib/session";

export default function AuthLayout({ children }: { children: ReactNode }) {
  return (
    <main className="flex flex-1 flex-col lg:grid lg:grid-cols-[minmax(0,5fr)_minmax(0,6fr)]">
      {/* Tách riêng phần đọc cookie để form vẫn được dựng sẵn và hiện ngay. */}
      <Suspense>
        <RedirectIfLoggedIn />
      </Suspense>
      <div className="order-last flex flex-1 flex-col px-6 py-8 sm:px-12 lg:order-first lg:min-h-dvh">
        <Logo />
        <div className="mx-auto flex w-full max-w-sm flex-1 flex-col justify-center py-10">{children}</div>
      </div>
      <AuthArtwork />
    </main>
  );
}

async function RedirectIfLoggedIn() {
  // Hỏi API chứ không chỉ nhìn cookie: nếu cookie hỏng, trang này và /boards sẽ chuyển qua lại vô tận.
  if (await getCurrentUser()) redirect("/boards");
  return null;
}

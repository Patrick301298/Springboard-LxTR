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
      <div className="flex flex-1 flex-col px-6 py-6 sm:px-12 sm:py-8 lg:min-h-dvh">
        <Logo />
        <div className="mx-auto flex w-full max-w-sm flex-1 flex-col pt-14 pb-10 sm:justify-center sm:pt-10">{children}</div>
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

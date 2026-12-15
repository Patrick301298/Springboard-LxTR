import { redirect } from "next/navigation";
import { Suspense, type ReactNode } from "react";
import { getCurrentUser } from "@/lib/current-user";

export default function AuthLayout({ children }: { children: ReactNode }) {
  return (
    <main className="flex flex-1 items-center justify-center p-6">
      {/* Tách riêng phần đọc cookie để form vẫn được dựng sẵn và hiện ngay. */}
      <Suspense>
        <RedirectIfLoggedIn />
      </Suspense>
      <div className="w-full max-w-sm">{children}</div>
    </main>
  );
}

async function RedirectIfLoggedIn() {
  // Hỏi API chứ không chỉ nhìn cookie: nếu cookie hỏng, trang này và /boards sẽ chuyển qua lại vô tận.
  if (await getCurrentUser()) redirect("/boards");
  return null;
}

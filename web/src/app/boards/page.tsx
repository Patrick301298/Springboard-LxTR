import type { Metadata } from "next";
import { Suspense } from "react";
import { LogoutButton } from "@/components/logout-button";
import { requireUser } from "@/lib/current-user";

export const metadata: Metadata = { title: "Board của tôi" };

export default function BoardsPage() {
  return (
    <>
      <header className="flex items-center justify-between border-b border-current/10 px-6 py-3">
        <span className="font-semibold">Kanban</span>
        <LogoutButton />
      </header>
      <main className="mx-auto w-full max-w-5xl flex-1 p-6">
        <h1 className="mb-4 text-2xl font-semibold">Board của tôi</h1>
        <Suspense fallback={<p className="opacity-70">Đang tải…</p>}>
          <Greeting />
        </Suspense>
      </main>
    </>
  );
}

async function Greeting() {
  const user = await requireUser();
  return <p>Xin chào, {user.displayName}. Danh sách board sẽ nằm ở đây.</p>;
}

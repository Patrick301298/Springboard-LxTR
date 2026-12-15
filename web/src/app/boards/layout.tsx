import Link from "next/link";
import { Suspense } from "react";
import { LogoutButton } from "@/components/logout-button";
import { QueryProvider } from "@/components/query-provider";
import { getCurrentUser } from "@/lib/session";

export default function BoardsLayout({ children }: LayoutProps<"/boards">) {
  return (
    <>
      <header className="flex items-center gap-4 border-b border-current/10 px-6 py-3">
        <Link href="/boards" className="mr-auto font-semibold">
          Kanban
        </Link>
        <Suspense>
          <UserName />
        </Suspense>
        <LogoutButton />
      </header>
      <QueryProvider>{children}</QueryProvider>
    </>
  );
}

async function UserName() {
  // Chỉ để hiển thị. Việc chuyển tới /login do từng trang lo khi lấy dữ liệu.
  const user = await getCurrentUser();
  return user && <span className="truncate text-sm opacity-70">{user.displayName}</span>;
}

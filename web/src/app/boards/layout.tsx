import Link from "next/link";
import { Suspense } from "react";
import { Avatar } from "@/components/avatar";
import { Logo } from "@/components/logo";
import { LogoutButton } from "@/components/logout-button";
import { QueryProvider } from "@/components/query-provider";
import { getCurrentUser } from "@/lib/session";

export default function BoardsLayout({ children }: LayoutProps<"/boards">) {
  return (
    <>
      <header className="flex items-center gap-3 border-b border-line bg-surface px-4 py-2.5 sm:px-6">
        <Link href="/boards" className="mr-auto rounded-lg">
          <Logo />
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
  if (!user) return null;

  return (
    <span className="flex min-w-0 items-center gap-2 text-sm font-medium">
      <Avatar userId={user.id} name={user.displayName} />
      <span className="truncate max-sm:sr-only">{user.displayName}</span>
    </span>
  );
}

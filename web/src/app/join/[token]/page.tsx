import type { Metadata } from "next";
import Link from "next/link";
import { redirect } from "next/navigation";
import { Suspense } from "react";
import { JoinBoard } from "@/components/join-board";
import { Logo } from "@/components/logo";
import { getInvitePreview } from "@/lib/invites";
import { getCurrentUser } from "@/lib/session";

export const metadata: Metadata = { title: "Lời mời vào board" };

export default function JoinPage({ params }: PageProps<"/join/[token]">) {
  return (
    <main className="flex flex-1 flex-col items-center justify-center gap-8 bg-sunken p-4">
      <Logo />
      <div className="w-full max-w-md rounded-2xl bg-surface p-6 text-center shadow-sm sm:p-8">
        <Suspense fallback={<p className="text-muted">Đang mở lời mời…</p>}>
          {params.then(({ token }) => (
            <Invitation token={token} />
          ))}
        </Suspense>
      </div>
    </main>
  );
}

async function Invitation({ token }: { token: string }) {
  const invite = await getInvitePreview(token);
  if (invite?.joinedBoardId) redirect(`/boards/${invite.joinedBoardId}`);

  if (!invite) {
    return (
      <>
        <h1 className="text-2xl font-bold">Link không dùng được</h1>
        <p className="mt-2 mb-6 text-muted">Link sai, đã bị tắt hoặc hết hạn. Hãy xin chủ board một link mới.</p>
        <Link href="/boards" className="font-semibold text-primary hover:underline">
          Về danh sách board
        </Link>
      </>
    );
  }

  const user = await getCurrentUser();
  return <JoinBoard token={token} invite={invite} email={user?.email} />;
}

import type { Metadata } from "next";
import { Suspense } from "react";
import { BoardGrid } from "@/components/board-grid";
import { CreateBoardForm } from "@/components/create-board-form";
import { getBoards } from "@/lib/boards";

export const metadata: Metadata = { title: "Board của tôi" };

export default function BoardsPage() {
  return (
    <main className="mx-auto flex w-full max-w-5xl flex-1 flex-col gap-6 p-6">
      <h1 className="text-2xl font-semibold">Board của tôi</h1>
      <CreateBoardForm />
      <Suspense fallback={<p className="opacity-70">Đang tải…</p>}>
        <MyBoards />
      </Suspense>
    </main>
  );
}

async function MyBoards() {
  return <BoardGrid boards={await getBoards()} />;
}

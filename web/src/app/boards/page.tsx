import type { Metadata } from "next";
import { Suspense } from "react";
import { BoardGrid } from "@/components/board-grid";
import { CreateBoardForm } from "@/components/create-board-form";
import { getBoards } from "@/lib/boards";

export const metadata: Metadata = { title: "Board của tôi" };

export default function BoardsPage() {
  return (
    <main className="mx-auto flex w-full max-w-6xl flex-1 flex-col gap-8 px-4 py-8 sm:px-6 sm:py-10">
      <div className="flex flex-wrap items-end justify-between gap-x-8 gap-y-5">
        <h1 className="text-3xl font-bold">Board của tôi</h1>
        <CreateBoardForm />
      </div>
      <Suspense fallback={<BoardGridSkeleton />}>
        <MyBoards />
      </Suspense>
    </main>
  );
}

async function MyBoards() {
  return <BoardGrid boards={await getBoards()} />;
}

function BoardGridSkeleton() {
  return (
    <div role="status" className="grid gap-5 sm:grid-cols-2 lg:grid-cols-3">
      <span className="sr-only">Đang tải…</span>
      {[0, 1, 2].map((index) => (
        <div key={index} className="h-52 rounded-xl bg-sunken motion-safe:animate-pulse" />
      ))}
    </div>
  );
}

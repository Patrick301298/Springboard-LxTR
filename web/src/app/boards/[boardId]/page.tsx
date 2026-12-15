import type { Metadata } from "next";
import { notFound } from "next/navigation";
import { Suspense } from "react";
import { BoardView } from "@/components/board-view";
import { getBoard } from "@/lib/boards";

export const metadata: Metadata = { title: "Board" };

export default function BoardPage({ params }: PageProps<"/boards/[boardId]">) {
  return (
    <main className="flex min-h-0 flex-1 flex-col p-6">
      <Suspense fallback={<p className="opacity-70">Đang tải board…</p>}>
        {params.then(({ boardId }) => (
          <LoadedBoard boardId={boardId} />
        ))}
      </Suspense>
    </main>
  );
}

async function LoadedBoard({ boardId }: { boardId: string }) {
  const board = await getBoard(boardId);
  return board ? <BoardView board={board} /> : notFound();
}

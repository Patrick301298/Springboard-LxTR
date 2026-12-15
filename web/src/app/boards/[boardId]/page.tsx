import { dehydrate, HydrationBoundary, QueryClient } from "@tanstack/react-query";
import type { Metadata } from "next";
import { notFound } from "next/navigation";
import { Suspense } from "react";
import { BoardView } from "@/components/board-view";
import { boardQuery } from "@/lib/board-query";
import { getBoard } from "@/lib/boards";

export const metadata: Metadata = { title: "Board" };

export default function BoardPage({ params }: PageProps<"/boards/[boardId]">) {
  return (
    <main className="flex min-h-0 flex-1 flex-col">
      <Suspense fallback={<BoardSkeleton />}>
        {params.then(({ boardId }) => (
          <LoadedBoard boardId={boardId} />
        ))}
      </Suspense>
    </main>
  );
}

function BoardSkeleton() {
  return (
    <div role="status" className="flex flex-1 gap-4 overflow-hidden p-4 pt-20 sm:p-6 sm:pt-20">
      <span className="sr-only">Đang tải board…</span>
      {[40, 64, 28].map((height) => (
        <div
          key={height}
          style={{ height: `${height / 4}rem` }}
          className="w-72 shrink-0 rounded-xl bg-sunken motion-safe:animate-pulse"
        />
      ))}
    </div>
  );
}

async function LoadedBoard({ boardId }: { boardId: string }) {
  const board = await getBoard(boardId);
  if (!board) notFound();

  // Chuyển dữ liệu vừa lấy vào cache của TanStack Query ở trình duyệt, từ đó trở đi cache là nguồn duy nhất.
  const queryClient = new QueryClient();
  queryClient.setQueryData(boardQuery(boardId).queryKey, board);

  return (
    <HydrationBoundary state={dehydrate(queryClient)}>
      <BoardView boardId={boardId} />
    </HydrationBoundary>
  );
}

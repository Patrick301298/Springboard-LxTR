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

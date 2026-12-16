"use client";

import { useInfiniteQuery } from "@tanstack/react-query";
import { ActivityRow } from "@/components/activity-row";
import { Button } from "@/components/button";
import { ErrorText } from "@/components/error-text";
import { IconButton } from "@/components/icon-button";
import { Modal } from "@/components/modal";
import { activitiesQuery } from "@/lib/activities-query";

export function ActivityDialog({ boardId, onClose }: { boardId: string; onClose: () => void }) {
  const { data, error, isPending, hasNextPage, isFetchingNextPage, fetchNextPage } = useInfiniteQuery(
    activitiesQuery(boardId),
  );

  return (
    <Modal label="Hoạt động" onClose={onClose}>
      <div className="flex flex-col gap-4">
        <div className="flex items-center justify-between">
          <h2 className="text-xl font-bold">Hoạt động</h2>
          <IconButton icon="close" aria-label="Đóng" onClick={onClose} />
        </div>
        {isPending && <p className="text-sm text-muted">Đang tải…</p>}
        {data && (
          <ul className="flex flex-col gap-4">
            {data.pages.flatMap((page) =>
              page.items.map((activity) => <ActivityRow key={activity.id} activity={activity} />),
            )}
          </ul>
        )}
        {data?.pages[0].items.length === 0 && <p className="text-sm text-muted">Chưa có hoạt động nào.</p>}
        <ErrorText error={error} />
        {hasNextPage && (
          <Button onClick={() => fetchNextPage()} disabled={isFetchingNextPage} className="self-center">
            {isFetchingNextPage ? "Đang tải…" : "Xem thêm"}
          </Button>
        )}
      </div>
    </Modal>
  );
}

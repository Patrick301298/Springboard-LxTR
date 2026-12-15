"use client";

import { useState } from "react";
import { BoardTitle } from "@/components/board-title";
import { DeleteBoardButton } from "@/components/delete-board-button";
import { MembersDialog } from "@/components/members-dialog";
import type { Board } from "@/types/board";

export function BoardHeader({ board }: { board: Board }) {
  const [showMembers, setShowMembers] = useState(false);

  return (
    <div className="mb-4 flex items-start justify-between gap-4">
      <BoardTitle board={board} />
      <div className="flex shrink-0 items-start gap-2">
        {board.role === "owner" && <DeleteBoardButton board={board} />}
        <button
          type="button"
          onClick={() => setShowMembers(true)}
          className="rounded-md border border-current/20 px-3 py-1.5 text-sm font-medium hover:bg-current/5"
        >
          Thành viên
        </button>
      </div>
      {showMembers && (
        <MembersDialog boardId={board.id} canManage={board.role === "owner"} onClose={() => setShowMembers(false)} />
      )}
    </div>
  );
}

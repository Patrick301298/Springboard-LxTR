"use client";

import { useState } from "react";
import { BoardTitle } from "@/components/board-title";
import { Button } from "@/components/button";
import { DeleteBoardButton } from "@/components/delete-board-button";
import { MembersDialog } from "@/components/members-dialog";
import type { Board } from "@/types/board";

export function BoardHeader({ board }: { board: Board }) {
  const [showMembers, setShowMembers] = useState(false);

  return (
    <div className="mb-5 flex flex-wrap items-start justify-between gap-x-6 gap-y-3">
      <BoardTitle board={board} />
      <div className="flex shrink-0 items-start gap-2">
        <Button variant="onBoard" size="sm" icon="users" onClick={() => setShowMembers(true)}>
          Thành viên
        </Button>
        {board.role === "owner" && <DeleteBoardButton board={board} />}
      </div>
      {showMembers && (
        <MembersDialog boardId={board.id} canManage={board.role === "owner"} onClose={() => setShowMembers(false)} />
      )}
    </div>
  );
}

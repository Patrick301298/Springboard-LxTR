"use client";

import { useState } from "react";
import { BoardTitle } from "@/components/board-title";
import { BoardViewers } from "@/components/board-viewers";
import { Button } from "@/components/button";
import { DeleteBoardButton } from "@/components/delete-board-button";
import { MembersDialog } from "@/components/members-dialog";
import type { Board } from "@/types/board";
import type { BoardViewer } from "@/types/realtime";

interface BoardHeaderProps {
  board: Board;
  viewers: BoardViewer[];
}

export function BoardHeader({ board, viewers }: BoardHeaderProps) {
  const [showMembers, setShowMembers] = useState(false);
  const isOwner = board.role === "owner";

  return (
    <div className="mb-5 flex flex-wrap items-start justify-between gap-x-6 gap-y-3">
      <BoardTitle board={board} />
      <div className="flex shrink-0 flex-wrap items-center gap-2">
        <BoardViewers viewers={viewers} />
        <Button variant="onBoard" size="sm" icon={isOwner ? "share" : "users"} onClick={() => setShowMembers(true)}>
          {isOwner ? "Chia sẻ" : "Thành viên"}
        </Button>
        {isOwner && <DeleteBoardButton board={board} />}
      </div>
      {showMembers && (
        <MembersDialog boardId={board.id} canManage={isOwner} onClose={() => setShowMembers(false)} />
      )}
    </div>
  );
}

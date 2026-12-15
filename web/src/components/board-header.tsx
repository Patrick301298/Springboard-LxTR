"use client";

import { useState } from "react";
import { MembersDialog } from "@/components/members-dialog";
import type { Board } from "@/types/board";

export function BoardHeader({ board }: { board: Board }) {
  const [showMembers, setShowMembers] = useState(false);

  return (
    <div className="mb-4 flex items-start justify-between gap-4">
      <h1 className="text-2xl font-semibold wrap-anywhere">{board.name}</h1>
      <button
        type="button"
        onClick={() => setShowMembers(true)}
        className="shrink-0 rounded-md border border-current/20 px-3 py-1.5 text-sm font-medium hover:bg-current/5"
      >
        Thành viên
      </button>
      {showMembers && (
        <MembersDialog boardId={board.id} canManage={board.role === "owner"} onClose={() => setShowMembers(false)} />
      )}
    </div>
  );
}

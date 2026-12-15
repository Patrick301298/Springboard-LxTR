"use client";

import { useState } from "react";
import { Button } from "@/components/button";
import { ErrorText } from "@/components/error-text";
import { ApiError, requestApi } from "@/lib/api-client";
import { withReturnTo } from "@/lib/return-to";
import { ROLE_LABELS } from "@/lib/role-labels";
import type { InvitePreview } from "@/types/invite";

interface JoinBoardProps {
  token: string;
  invite: InvitePreview;
  email: string | undefined;
}

/**
 * Phải bấm nút mới vào board. Không tự vào khi mở trang, vì app chat và trình duyệt hay tự mở link
 * để xem trước.
 */
export function JoinBoard({ token, invite, email }: JoinBoardProps) {
  const [error, setError] = useState<ApiError | null>(null);
  const [pending, setPending] = useState(false);

  async function handleJoin() {
    setPending(true);
    setError(null);

    try {
      const { boardId } = await requestApi<{ boardId: string }>("POST", `/api/invites/${token}/accept`, {});
      // Tải lại hẳn trang, để danh sách board trong cache của Next có board mới.
      // eslint-disable-next-line @next/next/no-location-assign-relative-destination
      window.location.assign(`/boards/${boardId}`);
    } catch (failure) {
      if (failure instanceof ApiError && failure.status === 401) {
        window.location.assign(withReturnTo("/login", `/join/${token}`));
        return;
      }
      setError(failure instanceof ApiError ? failure : new ApiError(0, {}));
      setPending(false);
    }
  }

  return (
    <div className="flex flex-col gap-6">
      <div>
        <p className="text-muted wrap-anywhere">{invite.ownerName} mời bạn vào board</p>
        <h1 className="mt-1 text-2xl font-bold wrap-anywhere">{invite.boardName}</h1>
      </div>
      <Button variant="primary" size="lg" onClick={handleJoin} disabled={pending}>
        {pending ? "Đang vào…" : "Tham gia"}
      </Button>
      <ErrorText error={error} />
      <p className="text-sm text-muted wrap-anywhere">
        Quyền: {ROLE_LABELS[invite.role]}.{email && ` Bạn đang dùng tài khoản ${email}.`}
      </p>
    </div>
  );
}

import { useState } from "react";
import { changedFields, toDraft, type CardDraft } from "@/lib/card-draft";
import type { Card } from "@/types/board";

/**
 * Bản nháp khi sửa card. Chỉ nhớ những ô người dùng đã sửa, kèm bản card lúc bắt đầu sửa.
 *
 * @param latest Card mới nhất trong cache, có thể đổi trong lúc form đang mở.
 */
export function useCardDraft(latest: Card) {
  const [started, setStarted] = useState(latest);
  const [edits, setEdits] = useState<Partial<CardDraft>>({});

  const changes = changedFields(toDraft(started), edits);
  const isDirty = Object.keys(changes).length > 0;
  // Chưa sửa gì thì cứ theo bản mới nhất, không có gì để xung đột.
  const base = isDirty ? started : latest;

  return {
    values: { ...toDraft(base), ...changes },
    isDirty,
    /** Gửi kèm khi lưu. Không dùng `latest.version`: như vậy bản cũ sẽ lọt qua kiểm tra của server. */
    version: base.version,
    /** Có người đã sửa card từ lúc bắt đầu gõ. */
    isStale: base.version !== latest.version,
    /** Những ô người kia đã sửa. */
    theirChanges: changedFields(toDraft(base), toDraft(latest)),

    edit(change: Partial<CardDraft>) {
      setStarted(base);
      setEdits({ ...changes, ...change });
    },
    /** Giữ các ô mình đã sửa, còn lại lấy theo bản mới. */
    keepMine() {
      setStarted(latest);
      setEdits(changes);
    },
    discardMine: () => setEdits({}),
  };
}

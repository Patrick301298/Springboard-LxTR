import { formatDueDate } from "@/lib/due-date";
import type { CardDraft } from "@/lib/card-draft";

interface CardConflictProps {
  theirChanges: Partial<CardDraft>;
  onKeepMine: () => void;
  onDiscardMine: () => void;
}

/** Hiện khi người khác sửa card trong lúc mình đang sửa. Để người dùng quyết định, không tự ghi đè. */
export function CardConflict({ theirChanges, onKeepMine, onDiscardMine }: CardConflictProps) {
  const { title, description, dueDate } = theirChanges;

  return (
    <div role="alert" className="flex flex-col gap-3 rounded-md border border-amber-500/50 bg-amber-500/10 p-3 text-sm">
      <p className="font-medium">Card vừa được người khác sửa. Bạn chưa lưu.</p>
      <dl className="flex flex-col gap-1">
        {title !== undefined && <Change field="Tiêu đề" value={title} />}
        {description !== undefined && <Change field="Mô tả" value={description || "(đã xóa)"} />}
        {dueDate !== undefined && <Change field="Hạn" value={dueDate ? formatDueDate(dueDate) : "(đã bỏ)"} />}
      </dl>
      <div className="flex flex-wrap gap-2">
        <button
          type="button"
          onClick={onKeepMine}
          className="rounded-md border border-current/20 px-3 py-1.5 font-medium hover:bg-current/5"
        >
          Giữ phần tôi sửa
        </button>
        <button type="button" onClick={onDiscardMine} className="rounded-md px-3 py-1.5 hover:bg-current/5">
          Bỏ phần tôi sửa, lấy bản mới
        </button>
      </div>
    </div>
  );
}

function Change({ field, value }: { field: string; value: string }) {
  return (
    <div>
      <dt className="inline opacity-70">{field} của họ: </dt>
      <dd className="line-clamp-3 inline whitespace-pre-wrap wrap-anywhere">{value}</dd>
    </div>
  );
}

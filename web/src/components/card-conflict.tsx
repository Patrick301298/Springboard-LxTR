import { Button } from "@/components/button";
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
    <div role="alert" className="flex flex-col gap-3 rounded-lg bg-note p-4 text-sm text-[#14161f]">
      <p className="font-semibold">Card vừa được người khác sửa. Bạn chưa lưu.</p>
      <dl className="flex flex-col gap-1">
        {title !== undefined && <Change field="Tiêu đề" value={title} />}
        {description !== undefined && <Change field="Mô tả" value={description || "(đã xóa)"} />}
        {dueDate !== undefined && <Change field="Hạn" value={dueDate ? formatDueDate(dueDate) : "(đã bỏ)"} />}
      </dl>
      <div className="flex flex-wrap gap-2">
        <Button size="sm" onClick={onKeepMine} className="border-current/40">
          Giữ phần tôi sửa
        </Button>
        <Button variant="ghost" size="sm" onClick={onDiscardMine}>
          Bỏ phần tôi sửa, lấy bản mới
        </Button>
      </div>
    </div>
  );
}

function Change({ field, value }: { field: string; value: string }) {
  return (
    <div>
      <dt className="inline">{field} của họ: </dt>
      <dd className="line-clamp-3 font-semibold whitespace-pre-wrap wrap-anywhere">{value}</dd>
    </div>
  );
}

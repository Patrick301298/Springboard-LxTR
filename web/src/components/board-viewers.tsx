import { Avatar } from "@/components/avatar";
import type { BoardViewer } from "@/types/realtime";

const MAX_SHOWN = 4;

/** Những người đang cùng mở board. Chỉ có một mình thì không hiện gì. */
export function BoardViewers({ viewers }: { viewers: BoardViewer[] }) {
  if (viewers.length < 2) return null;

  // Không để "+1": chỗ đó đủ cho chính người còn lại.
  const shown = viewers.length > MAX_SHOWN + 1 ? viewers.slice(0, MAX_SHOWN) : viewers;
  const hidden = viewers.slice(shown.length);
  const names = (people: BoardViewer[]) => people.map((viewer) => viewer.displayName).join(", ");

  return (
    <div className="mr-1 flex items-center gap-2">
      <span className="text-sm text-muted max-sm:sr-only">Đang xem</span>
      <span className="sr-only">: {names(viewers)}</span>
      <span aria-hidden className="flex -space-x-0.5">
        {shown.map(({ userId, displayName }) => (
          <span key={userId} title={displayName} className="rounded-full ring-2 ring-surface">
            <Avatar userId={userId} name={displayName} className="size-7 text-[11px]" />
          </span>
        ))}
        {hidden.length > 0 && (
          <span
            title={names(hidden)}
            className="flex size-7 items-center justify-center rounded-full bg-sunken text-[11px] font-semibold ring-2 ring-surface"
          >
            +{hidden.length}
          </span>
        )}
      </span>
    </div>
  );
}

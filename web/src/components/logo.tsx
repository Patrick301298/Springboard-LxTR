/** Ba cột của một board, cột giữa có tờ giấy nhớ. */
export function Logo() {
  return (
    <span className="flex items-center gap-2 text-lg font-bold">
      <svg viewBox="0 0 32 32" aria-hidden className="size-7">
        <rect width="32" height="32" rx="8" fill="#2342d6" />
        <rect x="6" y="7" width="5.5" height="18" rx="1.75" fill="#fff" />
        <rect x="13.25" y="7" width="5.5" height="9" rx="1.75" fill="#ffd23f" />
        <rect x="20.5" y="7" width="5.5" height="13" rx="1.75" fill="#fff" />
      </svg>
      Kanban
    </span>
  );
}

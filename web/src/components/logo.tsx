/** Một card vừa bật lên khỏi tấm ván nhún. Vẽ giống hệt app/icon.svg. */
export function LogoMark({ className = "size-7" }: { className?: string }) {
  return (
    <svg viewBox="0 0 32 32" aria-hidden className={className}>
      <rect width="32" height="32" rx="8" fill="#2342d6" />
      <rect x="14" y="5.5" width="11.5" height="8.5" rx="2" fill="#ffd23f" transform="rotate(14 19.75 9.75)" />
      <path d="M5.5 18.5C13 18.5 20 19.5 26.5 23.5" fill="none" stroke="#fff" strokeWidth="3.5" strokeLinecap="round" />
      <path d="M10 19v7" stroke="#fff" strokeWidth="3.5" strokeLinecap="round" />
    </svg>
  );
}

export function Logo() {
  return (
    <span className="flex items-center gap-2.5 text-lg font-bold tracking-tight">
      <LogoMark />
      Springboard
    </span>
  );
}

import type { ReactNode } from "react";

const TAGS = {
  docs: { text: "Tài liệu", width: 66, fill: "#d7efdd", ink: "#1c5a35" },
  urgent: { text: "Gấp", width: 46, fill: "#ffdcd6", ink: "#9a2413" },
  ui: { text: "Giao diện", width: 82, fill: "#dfe5ff", ink: "#2036a8" },
} as const;

/**
 * Hình minh họa: một card bật khỏi ván nhún, bay về chỗ trống trong cột "Xong". Chỉ để trang trí.
 * Các phần chính nằm giữa khung hình, vì điện thoại chỉ thấy một dải ngang ở giữa.
 */
export function AuthArtwork() {
  return (
    <div aria-hidden className="relative h-48 overflow-hidden bg-[#2342d6] select-none sm:h-72 lg:h-auto">
      <svg
        viewBox="0 0 760 800"
        preserveAspectRatio="xMidYMid slice"
        className="absolute inset-0 size-full"
        fontSize="17"
        fontWeight="500"
        fill="#14161f"
      >
        <Column x={36} title="Cần làm" bottom={318}>
          <Note y={72} title="Vẽ sơ đồ kiến trúc" tag="docs" />
          <Note y={182} title="Quay video demo" />
          <Note y={246} title="Viết README" />
        </Column>
        <Column x={280} title="Đang làm" bottom={254}>
          <Note y={72} title="Sửa lỗi đăng nhập" tag="urgent" />
          <Note y={182} title="Mời thành viên" />
        </Column>
        <Column x={524} title="Xong" bottom={386}>
          <Note y={72} title="Chốt màu và font" tag="ui" />
          <Note y={182} title="Tạo database" />
          <rect
            x="12" y="250" width="204" height="124" rx="14"
            fill="#2342d6" fillOpacity=".1" stroke="#2342d6" strokeOpacity=".45" strokeWidth="2" strokeDasharray="7 6"
          />
        </Column>

        {/* Chân ván cắm dưới nước, nên vẽ trước mặt nước. */}
        <path d="M128 500V800" stroke="#0f2280" strokeWidth="30" />
        <path d="M116 500V800" stroke="#1a35b4" strokeWidth="6" />
        <path d="M0 690C130 650 250 730 390 695S640 650 760 690V800H0Z" fill="#1c37ba" />
        <path d="M0 745C150 715 260 780 420 745S650 720 760 745V800H0Z" fill="#162d9c" />
        <path d="M-20 492C130 492 270 500 404 580" fill="none" stroke="#b9c5fb" strokeWidth="26" strokeLinecap="round" />
        <path d="M-20 484C130 484 270 492 404 572" fill="none" stroke="#fff" strokeWidth="20" strokeLinecap="round" />

        <path
          d="M410 540C420 480 440 440 468 412"
          fill="none" stroke="#fff" strokeOpacity=".7" strokeWidth="4" strokeLinecap="round" strokeDasharray="1 13"
        />
        <g transform="translate(440 366) rotate(-10)">
          <rect x="6" y="20" width="222" height="106" rx="16" fill="#0f2280" fillOpacity=".35" />
          <rect width="222" height="106" rx="16" fill="#ffd23f" />
          <text x="20" y="42" fontWeight="600">Kéo thả mượt hơn</text>
          <text x="20" y="76" fontSize="15" fill="#5c4700">Hạn hôm nay</text>
          <circle cx="190" cy="74" r="16" fill="#14161f" />
          <text x="190" y="79" textAnchor="middle" fontSize="13" fontWeight="600" fill="#fff">XT</text>
        </g>
      </svg>
    </div>
  );
}

/** Cột treo từ mép trên xuống. Tọa độ của phần bên trong tính từ góc trái của cột. */
function Column({ x, title, bottom, children }: { x: number; title: string; bottom: number; children: ReactNode }) {
  return (
    <g transform={`translate(${x} 0)`}>
      <rect y="-30" width="228" height={bottom + 30} rx="20" fill="#e9ecfb" />
      <text x="18" y="46" fontWeight="600">{title}</text>
      {children}
    </g>
  );
}

function Note({ y, title, tag }: { y: number; title: string; tag?: keyof typeof TAGS }) {
  const style = tag && TAGS[tag];
  return (
    <g transform={`translate(12 ${y})`}>
      <rect width="204" height={style ? 98 : 52} rx="13" fill="#fff" />
      <text x="16" y="33">{title}</text>
      {style && (
        <>
          <rect x="16" y="54" width={style.width} height="26" rx="6" fill={style.fill} />
          <text x={16 + style.width / 2} y="72" textAnchor="middle" fontSize="13" fontWeight="600" fill={style.ink}>{style.text}</text>
        </>
      )}
    </g>
  );
}

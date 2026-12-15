import type { ReactNode } from "react";

/** Hình minh họa: một board bị cắt ở mép, có người đang kéo một card. Chỉ để trang trí. */
export function AuthArtwork() {
  return (
    <div aria-hidden className="relative h-48 overflow-hidden bg-[#2342d6] select-none lg:h-auto">
      <div className="absolute top-8 left-6 flex origin-top-left scale-[0.62] -rotate-6 gap-5 text-[#14161f] sm:left-16 lg:top-[14%] lg:left-[4%] lg:scale-100 xl:scale-110">
        <Column title="Cần làm">
          <Note title="Vẽ sơ đồ kiến trúc" tag="Tài liệu" tagClass="bg-[#d7efdd] text-[#1c5a35]" />
          <Note title="Viết test kéo thả" tag="Test" tagClass="bg-[#dfe5ff] text-[#2036a8]" />
          <Note title="Thêm bộ lọc theo người" />
          <Note title="Đo thời gian tải trang" />
          <Note title="Viết README" tag="Tài liệu" tagClass="bg-[#d7efdd] text-[#1c5a35]" />
          <Note title="Quay video demo" />
          <Note title="Đưa lên server" tag="Backend" tagClass="bg-[#fde7c4] text-[#784500]" />
        </Column>
        <Column title="Đang làm">
          <Note title="Sửa lỗi đăng nhập" tag="Gấp" tagClass="bg-[#ffdcd6] text-[#9a2413]" />
          {/* Chỗ trống mà card đang kéo sẽ rơi vào. */}
          <div className="h-24 rounded-xl border-2 border-dashed border-[#2342d6]/40 bg-[#2342d6]/10" />
          <Note title="Dựng trang danh sách board" />
          <Note title="Mời thành viên vào board" tag="Giao diện" tagClass="bg-[#dfe5ff] text-[#2036a8]" />
          <Note title="Nhắc card sắp tới hạn" />
        </Column>
        <Column title="Xong">
          <Note title="Chốt màu và font" />
          <Note title="Tạo database" tag="Backend" tagClass="bg-[#fde7c4] text-[#784500]" />
        </Column>

        <div className="absolute top-44 left-[21rem] w-60 rotate-[9deg]">
          <div className="rounded-xl bg-[#ffd23f] p-4 shadow-[0_24px_40px_-8px_rgb(5_12_60/0.55)]">
            <p className="font-semibold">Kéo thả card mượt hơn</p>
            <p className="mt-3 text-sm text-[#5c4700]">Hạn hôm nay</p>
          </div>
          <svg viewBox="0 0 24 24" className="absolute -right-2 -bottom-7 size-9">
            <path d="M4 2l16 9-7 2-3 7z" fill="#14161f" stroke="#fff" strokeWidth="1.5" strokeLinejoin="round" />
          </svg>
          <span className="absolute -right-10 -bottom-13 rounded-md bg-[#14161f] px-2 py-0.5 text-sm font-medium text-white">
            An
          </span>
        </div>
      </div>
    </div>
  );
}

function Column({ title, children }: { title: string; children: ReactNode }) {
  return (
    <div className="flex w-64 shrink-0 flex-col gap-3 self-start rounded-2xl bg-[#e9ecfb] p-3">
      <p className="px-1 font-semibold">{title}</p>
      {children}
    </div>
  );
}

function Note({ title, tag, tagClass = "" }: { title: string; tag?: string; tagClass?: string }) {
  return (
    <div className="rounded-xl bg-white p-4 shadow-sm">
      <p className="font-medium">{title}</p>
      {tag && <span className={`mt-3 inline-block rounded px-2 py-0.5 text-xs font-semibold ${tagClass}`}>{tag}</span>}
    </div>
  );
}

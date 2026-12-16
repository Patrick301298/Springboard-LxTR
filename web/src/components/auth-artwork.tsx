import type { ReactNode } from "react";
import { Avatar } from "@/components/avatar";
import { Icon } from "@/components/icon";
import { LabelBadge } from "@/components/label-badge";
import { boardColorStyle } from "@/lib/board-color";
import type { Label } from "@/types/board";

const AN = { id: "000000000001", name: "Nguyễn Văn An" };
const KHOA = { id: "000000000005", name: "Trần Minh Khoa" };
const LINH = { id: "000000000002", name: "Phạm Thùy Linh" };

const URGENT: Label = { id: "1", name: "Gấp", color: "red" };
const DESIGN: Label = { id: "2", name: "Giao diện", color: "blue" };
const BACKEND: Label = { id: "3", name: "Backend", color: "orange" };
const DOCS: Label = { id: "4", name: "Tài liệu", color: "green" };

/**
 * Một board mẫu dựng bằng chính component của app, nên luôn giống sản phẩm và theo cả giao diện tối.
 * Chỉ để trang trí, và chỉ hiện trên màn hình rộng: điện thoại dành chỗ cho form.
 */
export function AuthArtwork() {
  return (
    <div className="hidden p-3 lg:block">
      <div className="relative h-full overflow-hidden rounded-3xl bg-[#1e3ac4] bg-[radial-gradient(60rem_40rem_at_100%_0%,#5c7dff,transparent_70%),radial-gradient(50rem_40rem_at_0%_100%,#14268a,transparent_70%)] pt-14 pl-12 text-white xl:pt-16 xl:pl-16">
        <p className="max-w-md pr-8 text-3xl leading-tight font-bold tracking-tight text-balance xl:text-4xl">
          Cả nhóm cùng nhìn một bảng
        </p>
        <p className="mt-3 max-w-md pr-8 text-white/80">Ai kéo một card, mọi người thấy ngay.</p>

        <div aria-hidden className="absolute top-52 -bottom-8 left-12 w-[80rem] select-none xl:top-56 xl:left-16">
          <div
            style={boardColorStyle(KHOA.id)}
            className="h-full rounded-2xl bg-background text-sm text-foreground shadow-[0_32px_80px_-16px_rgb(6_14_70/0.65)] ring-1 ring-white/15"
          >
            <div className="board-ground h-full overflow-hidden rounded-2xl p-5">
              <div className="mb-5 flex items-center gap-3">
                <span className="size-4 rounded bg-(--board)" />
                <span className="text-lg font-bold">Ra mắt sản phẩm</span>
                <span className="flex -space-x-2">
                  {[AN, KHOA, LINH].map((person) => (
                    <Avatar key={person.id} userId={person.id} name={person.name} className="size-7 text-[10px] ring-2 ring-background" />
                  ))}
                </span>
              </div>

              <div className="flex items-start gap-4">
                <Column title="Cần làm" count={6}>
                  <Note title="Viết hướng dẫn sử dụng" labels={[DOCS]} due="28/12" people={[LINH]} />
                  <Note title="Thêm bộ lọc theo người" labels={[DESIGN]} />
                  <Note title="Đo thời gian tải trang" due="05/01" people={[AN]} />
                  <Note title="Quay video giới thiệu" people={[KHOA]} />
                  <Note title="Viết câu hỏi thường gặp" labels={[DOCS]} people={[LINH]} />
                  <Note title="Dọn các bảng không dùng" labels={[BACKEND]} due="12/01" people={[AN]} />
                </Column>
                <Column title="Đang làm" count={4}>
                  <Note title="Sửa lỗi đăng nhập trên điện thoại" labels={[URGENT, DESIGN]} due="18/12" people={[AN, KHOA]} />
                  {/* Chỗ card đang kéo sẽ rơi vào. */}
                  <div className="h-24 rounded-lg border-2 border-dashed border-(--board)/40 bg-(--board)/10" />
                  <Note title="Gửi thông báo cho nhóm" labels={[BACKEND]} people={[KHOA]} />
                  <Note title="Dựng trang giới thiệu" labels={[DESIGN]} due="22/12" people={[LINH]} />
                  <Note title="Viết test cho phần phân quyền" labels={[BACKEND]} people={[AN]} />
                </Column>
                <Column title="Xong" count={5}>
                  <Note title="Chốt màu và font" labels={[DESIGN]} people={[LINH]} />
                  <Note title="Tạo database" labels={[BACKEND]} people={[KHOA]} />
                  <Note title="Đăng nhập và đăng ký" labels={[BACKEND]} people={[AN]} />
                  <Note title="Mời thành viên bằng link" people={[KHOA, LINH]} />
                  <Note title="Giao diện tối" labels={[DESIGN]} people={[LINH]} />
                </Column>
                <Column title="Ý tưởng" count={2}>
                  <Note title="Nhắc card sắp tới hạn" />
                  <Note title="Lưu trữ card cũ" labels={[BACKEND]} />
                </Column>
              </div>
            </div>
          </div>

          <div className="absolute top-[14.5rem] left-[17rem] w-64 text-sm text-foreground">
            <div className="rotate-3 rounded-lg shadow-2xl">
              <Note title="Kéo thả card mượt hơn" labels={[DESIGN]} due="20/12" />
            </div>
            <svg viewBox="0 0 24 24" className="absolute right-0 -bottom-1 size-7">
              <path d="M4 2l16 9-7 2-3 7z" fill="#b03a78" stroke="#fff" strokeWidth="1.5" strokeLinejoin="round" />
            </svg>
            <span className="absolute -right-10 -bottom-3 rounded-md bg-[#b03a78] px-2 py-0.5 text-xs font-semibold text-white">
              Linh
            </span>
          </div>
        </div>
      </div>
    </div>
  );
}

function Column({ title, count, children }: { title: string; count: number; children: ReactNode }) {
  return (
    <div className="flex w-72 shrink-0 flex-col gap-2 rounded-xl bg-sunken p-3">
      <p className="mb-1 flex items-center gap-2 px-1 font-semibold">
        {title}
        <span className="rounded-full bg-current/10 px-2 text-xs leading-5">{count}</span>
      </p>
      {children}
    </div>
  );
}

interface NoteProps {
  title: string;
  labels?: Label[];
  due?: string;
  people?: { id: string; name: string }[];
}

function Note({ title, labels = [], due, people = [] }: NoteProps) {
  return (
    <div className="rounded-lg border border-transparent bg-surface p-3 shadow-sm dark:border-line">
      <p className="font-medium">{title}</p>
      <div className="mt-2 flex items-center gap-1.5">
        {labels.map((label) => (
          <LabelBadge key={label.id} label={label} />
        ))}
        {due && (
          <span className="flex items-center gap-1 text-xs text-muted">
            <Icon name="calendar" className="size-3" />
            {due}
          </span>
        )}
        <span className="ml-auto flex -space-x-1.5">
          {people.map((person) => (
            <Avatar key={person.id} userId={person.id} name={person.name} className="size-6 text-[10px]" />
          ))}
        </span>
      </div>
    </div>
  );
}

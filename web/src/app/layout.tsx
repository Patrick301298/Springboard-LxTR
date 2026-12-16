import type { Metadata } from "next";
import { Be_Vietnam_Pro } from "next/font/google";
import "./globals.css";

export const metadata: Metadata = {
  title: { default: "Springboard", template: "%s | Springboard" },
  description: "Bảng Kanban cộng tác thời gian thực",
};

// Next tải font lúc build rồi tự phục vụ, trình duyệt không gọi tới Google.
const beVietnam = Be_Vietnam_Pro({
  subsets: ["latin", "vietnamese"],
  weight: ["400", "500", "600", "700"],
  variable: "--font-be-vietnam",
});

export default function RootLayout({ children }: LayoutProps<"/">) {
  // Extension của trình duyệt hay chèn thuộc tính vào html và body trước khi React chạy.
  // suppressHydrationWarning chỉ bỏ qua đúng hai thẻ này, lệch ở bên trong vẫn được báo.
  return (
    <html lang="vi" className={`h-full antialiased ${beVietnam.variable}`} suppressHydrationWarning>
      <body className="flex min-h-full flex-col" suppressHydrationWarning>{children}</body>
    </html>
  );
}

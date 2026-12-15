"use client";

import { useState } from "react";
import { Button } from "@/components/button";

export function LogoutButton() {
  const [pending, setPending] = useState(false);

  async function handleClick() {
    setPending(true);
    try {
      const response = await fetch("/api/auth/logout", { method: "POST" });
      if (response.ok) {
        // Tải lại hẳn trang để xóa sạch dữ liệu của người vừa đăng xuất khỏi bộ nhớ.
        // eslint-disable-next-line @next/next/no-location-assign-relative-destination
        window.location.assign("/login");
        return;
      }
    } catch {
      // Mất mạng: rơi xuống dưới để bật lại nút cho người dùng thử lại.
    }
    setPending(false);
  }

  return (
    <Button variant="ghost" size="sm" icon="logout" onClick={handleClick} disabled={pending}>
      Đăng xuất
    </Button>
  );
}

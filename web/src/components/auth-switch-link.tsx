"use client";

import Link from "next/link";
import { useSearchParams } from "next/navigation";
import { Suspense, type ReactNode } from "react";
import { withReturnTo } from "@/lib/return-to";

interface AuthSwitchLinkProps {
  href: "/login" | "/register";
  children: ReactNode;
}

const CLASS_NAME = "font-semibold text-primary hover:underline";

/** Link qua lại giữa đăng nhập và đăng ký. Giữ `next` để người được mời không mất trang mời. */
export function AuthSwitchLink({ href, children }: AuthSwitchLinkProps) {
  return (
    // Query string chỉ có lúc chạy. Suspense để phần còn lại của trang vẫn được dựng sẵn.
    <Suspense
      fallback={
        <Link href={href} className={CLASS_NAME}>
          {children}
        </Link>
      }
    >
      <LinkWithReturnTo href={href}>{children}</LinkWithReturnTo>
    </Suspense>
  );
}

function LinkWithReturnTo({ href, children }: AuthSwitchLinkProps) {
  const next = useSearchParams().get("next");
  return (
    <Link href={withReturnTo(href, next)} className={CLASS_NAME}>
      {children}
    </Link>
  );
}

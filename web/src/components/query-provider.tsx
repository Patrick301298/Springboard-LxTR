"use client";

import { MutationCache, QueryCache, QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { useState, type ReactNode } from "react";
import { ApiError } from "@/lib/api-client";

const MAX_RETRIES = 2;

export function QueryProvider({ children }: { children: ReactNode }) {
  // Tạo trong state chứ không ở cấp module: trên server, biến module dùng chung cho mọi người dùng.
  const [client] = useState(createQueryClient);
  return <QueryClientProvider client={client}>{children}</QueryClientProvider>;
}

function createQueryClient() {
  return new QueryClient({
    queryCache: new QueryCache({ onError: redirectIfLoggedOut }),
    mutationCache: new MutationCache({ onError: redirectIfLoggedOut }),
    defaultOptions: {
      queries: {
        // Dữ liệu server vừa nạp sẵn thì không cần tải lại ngay khi trang hiện ra.
        staleTime: 30_000,
        // Lỗi 4xx thử lại cũng vậy thôi.
        retry: (failures, error) => failures < MAX_RETRIES && !isClientError(error),
      },
    },
  });
}

function isClientError(error: Error): boolean {
  return error instanceof ApiError && error.status >= 400 && error.status < 500;
}

function redirectIfLoggedOut(error: Error) {
  if (error instanceof ApiError && error.status === 401) {
    // eslint-disable-next-line @next/next/no-location-assign-relative-destination
    window.location.assign("/login");
  }
}

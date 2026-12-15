/**
 * Trang duy nhất cần quay lại sau khi đăng nhập là trang mời. Chỉ nhận đúng dạng này: nếu nhận mọi URL
 * thì link /login?next=https://trang-gia-mao sẽ đưa người vừa đăng nhập sang trang của kẻ xấu.
 */
const JOIN_PATH = /^\/join\/[\w-]+$/;

/** Nơi cần tới sau khi đăng nhập. */
export function returnPath(next: string | null): string {
  return next && JOIN_PATH.test(next) ? next : "/boards";
}

/** Thêm `next` vào link tới /login hoặc /register nếu cần quay lại `path`. */
export function withReturnTo(page: "/login" | "/register", path: string | null): string {
  return path && JOIN_PATH.test(path) ? `${page}?next=${encodeURIComponent(path)}` : page;
}

/** Ngày dạng "YYYY-MM-DD", không có giờ. So sánh chuỗi cũng là so sánh ngày. */
type DateString = string;

/** Không dùng `new Date("2026-12-20")`: nó hiểu là nửa đêm UTC, ở múi giờ âm sẽ lùi thành ngày 19. */
export function formatDueDate(date: DateString): string {
  const [year, month, day] = date.split("-");
  return `${day}/${month}/${year}`;
}

/** Ngày theo múi giờ của máy. `toISOString()` trả ngày UTC, ở Việt Nam sẽ sai từ 0 đến 7 giờ sáng. */
export function toDateString(date: Date): DateString {
  const pad = (value: number, length = 2) => String(value).padStart(length, "0");
  return `${pad(date.getFullYear(), 4)}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}`;
}

export type DueStatus = "overdue" | "today" | "upcoming";

export function dueStatus(dueDate: DateString, today: DateString): DueStatus {
  if (dueDate === today) return "today";
  return dueDate < today ? "overdue" : "upcoming";
}

/** Định dạng lỗi chung của API (RFC 7807). */
export interface ProblemDetails {
  title?: string;
  status?: number;
  detail?: string;
  /** Lỗi theo từng field, chỉ có khi validation thất bại. */
  errors?: Record<string, string[]>;
}

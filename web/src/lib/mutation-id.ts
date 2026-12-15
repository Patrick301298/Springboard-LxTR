/** Dùng ở cả trình duyệt lẫn BFF. API đọc đúng tên này. */
export const MUTATION_ID_HEADER = "X-Client-Mutation-Id";

/** Thừa sức chứa các request đang bay. Chỉ để danh sách không phình mãi khi mất kết nối realtime. */
const MAX_REMEMBERED = 100;
const ownIds = new Set<string>();

/**
 * Id cho một lần thay đổi dữ liệu. Sự kiện realtime mang id này là do chính tab này gây ra.
 *
 * `randomUUID` chỉ có trên HTTPS và localhost. Thiếu nó thì không gửi id, và tab này tải lại thừa một lần
 * sau mỗi thao tác chứ không sai dữ liệu.
 */
export function newMutationId(): string | undefined {
  const id = globalThis.crypto?.randomUUID?.();
  if (!id) return undefined;

  ownIds.add(id);
  if (ownIds.size > MAX_REMEMBERED) {
    // Set giữ thứ tự thêm vào, nên phần tử đầu là cũ nhất.
    for (const oldest of ownIds) {
      ownIds.delete(oldest);
      break;
    }
  }
  return id;
}

export const isOwnMutation = (id: string | null): boolean => id !== null && ownIds.has(id);

import type { ActivityContent } from "../types/activity";
import { formatDueDate } from "./due-date.ts";
import { ROLE_LABELS } from "./role-labels.ts";

const quote = (text: string) => `“${text}”`;

/** Phần câu đứng sau tên người làm, ví dụ: đã chuyển “Viết CV” từ “Cần làm” sang “Xong”. */
export function describeActivity({ type, payload }: ActivityContent): string {
  switch (type) {
    case "boardCreated":
      return `đã tạo board ${quote(payload.name)}`;
    case "boardRenamed":
      return `đã đổi tên board từ ${quote(payload.from)} thành ${quote(payload.to)}`;
    case "listCreated":
      return `đã thêm list ${quote(payload.list)}`;
    case "listRenamed":
      return `đã đổi tên list từ ${quote(payload.from)} thành ${quote(payload.to)}`;
    case "listDeleted":
      return `đã xóa list ${quote(payload.list)}`;
    case "cardCreated":
      return `đã thêm card ${quote(payload.card)} vào ${quote(payload.list)}`;
    case "cardUpdated":
      return `đã sửa card ${quote(payload.card)}: ${cardChanges(payload)}`;
    case "cardMoved":
      return `đã chuyển card ${quote(payload.card)} từ ${quote(payload.from)} sang ${quote(payload.to)}`;
    case "cardDeleted":
      return `đã xóa card ${quote(payload.card)}`;
    case "cardAssigned":
      return `đã giao card ${quote(payload.card)} cho ${payload.member}`;
    case "cardUnassigned":
      return `đã gỡ ${payload.member} khỏi card ${quote(payload.card)}`;
    case "cardLabelAdded":
      return `đã gắn label ${quote(payload.label)} vào card ${quote(payload.card)}`;
    case "cardLabelRemoved":
      return `đã gỡ label ${quote(payload.label)} khỏi card ${quote(payload.card)}`;
    case "labelCreated":
      return `đã tạo label ${quote(payload.label)}`;
    case "labelUpdated":
      return payload.from === payload.to
        ? `đã đổi màu label ${quote(payload.to)}`
        : `đã sửa label ${quote(payload.from)} thành ${quote(payload.to)}`;
    case "labelDeleted":
      return `đã xóa label ${quote(payload.label)}`;
    case "memberAdded":
      return `đã thêm ${payload.member} với quyền ${quote(ROLE_LABELS[payload.role])}`;
    case "memberJoined":
      return "đã vào board bằng link mời";
    case "memberRoleChanged":
      return `đã đổi quyền của ${payload.member} thành ${quote(ROLE_LABELS[payload.role])}`;
    case "memberRemoved":
      return `đã gỡ ${payload.member} khỏi board`;
    default:
      // Chỉ xảy ra khi API đã lên bản mới còn tab này chưa tải lại.
      return "đã thay đổi board";
  }
}

type CardUpdate = Extract<ActivityContent, { type: "cardUpdated" }>["payload"];

function cardChanges({ newTitle, descriptionChanged, dueDateChanged, dueDate }: CardUpdate): string {
  return [
    newTitle !== null && `tiêu đề thành ${quote(newTitle)}`,
    descriptionChanged && "mô tả",
    dueDateChanged && (dueDate ? `hạn thành ${formatDueDate(dueDate)}` : "bỏ hạn"),
  ]
    .filter(Boolean)
    .join(", ");
}

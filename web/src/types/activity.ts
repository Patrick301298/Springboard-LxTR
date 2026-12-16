import type { AssignableRole } from "./member";

interface OnCard {
  cardId: string;
  /** Tiêu đề tại lúc đó, có thể khác bây giờ. */
  card: string;
}

/** Nội dung theo từng loại. Khớp với các record trong ActivityDetails.cs. */
interface ActivityPayloads {
  boardCreated: { name: string };
  boardRenamed: { from: string; to: string };
  listCreated: { list: string };
  listRenamed: { from: string; to: string };
  listDeleted: { list: string };
  cardCreated: OnCard & { list: string };
  cardUpdated: OnCard & {
    newTitle: string | null;
    descriptionChanged: boolean;
    dueDateChanged: boolean;
    /** Dạng "YYYY-MM-DD". */
    dueDate: string | null;
  };
  cardMoved: OnCard & { from: string; to: string };
  cardDeleted: OnCard;
  cardAssigned: OnCard & { member: string };
  cardUnassigned: OnCard & { member: string };
  cardLabelAdded: OnCard & { label: string };
  cardLabelRemoved: OnCard & { label: string };
  labelCreated: { label: string };
  labelUpdated: { from: string; to: string };
  labelDeleted: { label: string };
  memberAdded: { member: string; role: AssignableRole };
  memberJoined: Record<string, never>;
  memberRoleChanged: { member: string; role: AssignableRole };
  memberRemoved: { member: string };
}

/** Union theo `type`: kiểm tra `type` xong thì TypeScript biết `payload` có gì. */
export type ActivityContent = {
  [T in keyof ActivityPayloads]: { type: T; payload: ActivityPayloads[T] };
}[keyof ActivityPayloads];

export type Activity = ActivityContent & {
  id: number;
  actorId: string;
  actorName: string;
  /** Thời điểm dạng ISO 8601. */
  createdAt: string;
};

export interface ActivityPage {
  /** Mới nhất đứng đầu. */
  items: Activity[];
  hasMore: boolean;
}

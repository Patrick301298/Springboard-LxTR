import "server-only";
import type { InvitePreview } from "@/types/invite";
import { getAsUser } from "./session";

/** `null` nếu link sai, đã tắt hoặc hết hạn. */
export function getInvitePreview(token: string): Promise<InvitePreview | null> {
  return getAsUser<InvitePreview>(`/invites/${encodeURIComponent(token)}`, `/join/${token}`);
}

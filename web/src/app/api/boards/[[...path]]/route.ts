import type { ApiMethod } from "@/lib/api";
import { forwardAsUser } from "@/lib/forward-as-user";

/** Chuyển /api/boards/... sang /boards/... của API. */
function forwardTo(method: ApiMethod) {
  return async (request: Request, { params }: RouteContext<"/api/boards/[[...path]]">): Promise<Response> => {
    const { path = [] } = await params;
    return forwardAsUser(request, method, ["boards", ...path]);
  };
}

export const GET = forwardTo("GET");
export const POST = forwardTo("POST");
export const PUT = forwardTo("PUT");
export const PATCH = forwardTo("PATCH");
export const DELETE = forwardTo("DELETE");

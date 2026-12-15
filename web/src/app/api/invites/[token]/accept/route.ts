import { forwardAsUser } from "@/lib/forward-as-user";

export async function POST(
  request: Request,
  { params }: RouteContext<"/api/invites/[token]/accept">,
): Promise<Response> {
  const { token } = await params;
  return forwardAsUser(request, "POST", ["invites", token, "accept"]);
}

import { callApi } from "@/lib/api";
import { jsonRoute, logIn } from "@/lib/auth-route";
import { forward } from "@/lib/bff";

/** Đăng ký rồi đăng nhập luôn. */
export const POST = jsonRoute(async (body) => {
  const response = await callApi("/auth/register", { method: "POST", body });
  if (!response.ok) return forward(response);

  // Parse an toàn: API vừa chấp nhận body này.
  const { email, password }: { email: string; password: string } = JSON.parse(body);
  return logIn(JSON.stringify({ email, password }));
});

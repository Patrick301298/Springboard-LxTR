import { callApi } from "@/lib/api";
import { forwardError, jsonRoute, logIn } from "@/lib/auth-route";

/** Đăng ký rồi đăng nhập luôn. */
export const POST = jsonRoute(async (body) => {
  const response = await callApi("/auth/register", { method: "POST", body });
  if (!response.ok) return forwardError(response);

  // Parse an toàn: API vừa chấp nhận body này.
  const { email, password }: { email: string; password: string } = JSON.parse(body);
  return logIn(JSON.stringify({ email, password }));
});

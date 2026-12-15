import { jsonRoute, logIn } from "@/lib/auth-route";

export const POST = jsonRoute(logIn);

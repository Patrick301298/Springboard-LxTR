import type { ComponentProps } from "react";
import { ROLE_LABELS } from "@/lib/role-labels";
import type { AssignableRole } from "@/types/member";

const ROLES: AssignableRole[] = ["editor", "viewer"];

interface RoleSelectProps extends Omit<ComponentProps<"select">, "value" | "onChange" | "children"> {
  value: AssignableRole;
  onValueChange: (role: AssignableRole) => void;
}

export function RoleSelect({ value, onValueChange, ...props }: RoleSelectProps) {
  return (
    <select
      value={value}
      onChange={(event) => {
        const role = ROLES.find((candidate) => candidate === event.target.value);
        if (role) onValueChange(role);
      }}
      className="rounded-md border border-current/20 bg-background px-2 py-2 text-sm disabled:opacity-50"
      {...props}
    >
      {ROLES.map((role) => (
        <option key={role} value={role}>
          {ROLE_LABELS[role]}
        </option>
      ))}
    </select>
  );
}

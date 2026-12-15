import { useId, type ComponentProps } from "react";

interface FormFieldProps extends ComponentProps<"input"> {
  label: string;
  errors?: string[];
}

export function FormField({ label, errors, ...input }: FormFieldProps) {
  const id = useId();
  const errorId = `${id}-error`;

  return (
    <div className="flex flex-col gap-1">
      <label htmlFor={id} className="text-sm font-medium">
        {label}
      </label>
      <input
        id={id}
        required
        aria-invalid={errors ? true : undefined}
        aria-describedby={errors ? errorId : undefined}
        className="rounded-md border border-current/20 bg-transparent px-3 py-2 aria-invalid:border-red-600"
        {...input}
      />
      {errors && (
        <p id={errorId} role="alert" className="text-sm text-red-600 dark:text-red-400">
          {errors.join(" ")}
        </p>
      )}
    </div>
  );
}

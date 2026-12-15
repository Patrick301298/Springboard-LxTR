import { useId, type ComponentProps } from "react";

interface FormFieldProps extends ComponentProps<"input"> {
  label: string;
  errors?: string[];
  hint?: string;
}

export function FormField({ label, errors, hint, ...input }: FormFieldProps) {
  const id = useId();
  const noteId = `${id}-note`;

  return (
    <div className="flex flex-col gap-1.5">
      <label htmlFor={id} className="text-sm font-medium">
        {label}
      </label>
      <input
        id={id}
        required
        aria-invalid={errors ? true : undefined}
        aria-describedby={errors || hint ? noteId : undefined}
        className="field py-2.5"
        {...input}
      />
      {errors ? (
        <p id={noteId} role="alert" className="text-sm text-danger">
          {errors.join(" ")}
        </p>
      ) : (
        hint && (
          <p id={noteId} className="text-sm text-muted">
            {hint}
          </p>
        )
      )}
    </div>
  );
}

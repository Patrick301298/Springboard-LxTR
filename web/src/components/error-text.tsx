export function ErrorText({ id, error }: { id?: string; error: Error | null }) {
  if (!error) return null;

  return (
    <p id={id} role="alert" className="text-sm text-red-600 dark:text-red-400">
      {error.message}
    </p>
  );
}

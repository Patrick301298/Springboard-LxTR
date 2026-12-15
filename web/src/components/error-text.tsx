export function ErrorText({ id, error }: { id?: string; error: Error | null }) {
  if (!error) return null;

  return (
    <p id={id} role="alert" className="text-sm text-danger">
      {error.message}
    </p>
  );
}

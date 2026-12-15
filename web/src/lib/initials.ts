/** Chữ đầu của từ đầu và từ cuối: "Nguyễn Văn An" thành "NA". */
export function initials(name: string): string {
  const words = name.trim().split(/\s+/);
  const picked = words.length > 1 ? [words[0], words[words.length - 1]] : words;
  // Spread để không cắt đôi emoji.
  return picked.map((word) => [...word][0] ?? "").join("").toUpperCase();
}

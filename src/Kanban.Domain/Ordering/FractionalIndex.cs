namespace Kanban.Domain.Ordering;

/// <summary>
/// Sinh khóa sắp xếp dạng chuỗi, so sánh theo byte (collation "C" trong Postgres, ordinal trong .NET).
/// Khóa gồm 6 ký tự đầu là một số hệ 36, có thể kèm phần đuôi để chen vào giữa hai khóa liền nhau:
/// <c>000001 &lt; 000001i &lt; 000002</c>.
/// </summary>
public static class FractionalIndex
{
    private const string Digits = "0123456789abcdefghijklmnopqrstuvwxyz";
    private const int PrefixLength = 6;

    /// <summary>Khóa đứng sau <paramref name="last"/>, hoặc khóa đầu tiên nếu <c>null</c>.</summary>
    public static string After(string? last)
    {
        // Tăng phần số rồi bỏ đuôi, nên thêm vào cuối bao nhiêu lần khóa cũng không dài ra.
        var next = last is null ? 1 : ParsePrefix(last) + 1;

        var key = new char[PrefixLength];
        for (var i = PrefixLength - 1; i >= 0; i--)
        {
            key[i] = Digits[(int)(next % Digits.Length)];
            next /= Digits.Length;
        }

        return next == 0 ? new string(key) : throw new InvalidOperationException("Đã dùng hết khóa sắp xếp.");
    }

    private static long ParsePrefix(string key)
    {
        if (key.Length < PrefixLength)
        {
            throw new ArgumentException($"Khóa sắp xếp không hợp lệ: '{key}'.", nameof(key));
        }

        long value = 0;
        foreach (var character in key.AsSpan(0, PrefixLength))
        {
            var digit = Digits.IndexOf(character);
            if (digit < 0)
            {
                throw new ArgumentException($"Khóa sắp xếp không hợp lệ: '{key}'.", nameof(key));
            }

            value = value * Digits.Length + digit;
        }

        return value;
    }
}

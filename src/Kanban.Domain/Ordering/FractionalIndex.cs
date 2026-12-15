using System.Text;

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

    /// <summary>
    /// Khóa dài hơn mức này thì nên đánh lại khóa cho cả list. Phải chèn liên tục hơn 100 lần vào
    /// cùng một khe mới tới, nên việc đánh lại rất hiếm.
    /// </summary>
    public const int MaxLength = 32;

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

    /// <summary>
    /// Khóa nằm giữa hai khóa, để chèn một phần tử mà không phải sửa các phần tử khác.
    /// <paramref name="before"/> là <c>null</c> khi chèn vào đầu, <paramref name="after"/> là
    /// <c>null</c> khi chèn vào cuối.
    /// </summary>
    /// <remarks>
    /// Khóa trả về phải:
    /// <list type="bullet">
    /// <item>lớn hơn hẳn <paramref name="before"/> và nhỏ hơn hẳn <paramref name="after"/> (so sánh ordinal);</item>
    /// <item>có ít nhất 6 ký tự, chỉ gồm 0-9 và a-z;</item>
    /// <item>không kết thúc bằng '0' nếu dài hơn 6 ký tự.</item>
    /// </list>
    /// </remarks>
    /// <exception cref="ArgumentException">Khóa không hợp lệ, hoặc before không nhỏ hơn after.</exception>
    public static string Between(string? before, string? after)
    {
        if (before is not null)
        {
            EnsureValid(before, nameof(before));
        }

        if (after is null)
        {
            return After(before);
        }

        EnsureValid(after, nameof(after));
        if (string.CompareOrdinal(before, after) >= 0)
        {
            throw new ArgumentException($"'{before}' phải đứng trước '{after}'.", nameof(before));
        }

        // Duyệt từng chữ số từ trái sang, chép lại chữ số của before cho tới khi gặp vị trí còn chỗ ở giữa.
        var key = new StringBuilder();
        var boundedByAfter = true;
        for (var i = 0; ; i++)
        {
            // before hết ký tự thì coi như '0', giống 0,1 = 0,10.
            var low = before is not null && i < before.Length ? Digits.IndexOf(before[i]) : 0;
            // EnsureValid bảo đảm after không hết ký tự khi vẫn còn ràng buộc.
            var high = boundedByAfter ? Digits.IndexOf(after[i]) : Digits.Length;

            if (high - low > 1)
            {
                // Lấy chính giữa để hai phía còn nhiều chỗ như nhau, khóa lâu phải dài ra.
                key.Append(Digits[(low + high) / 2]);
                return key.ToString().PadRight(PrefixLength, '0');
            }

            key.Append(Digits[low]);
            if (low < high)
            {
                // Khóa đã nhỏ hơn after ở vị trí này, nên các chữ số sau chỉ còn phải lớn hơn before.
                boundedByAfter = false;
            }
        }
    }

    private static void EnsureValid(string key, string parameterName)
    {
        // Không khóa nào đứng trước "000000", cũng không có gì nằm giữa "000001" và "0000010".
        var valid = key.Length >= PrefixLength
            && key.All(Digits.Contains)
            && (key.Length == PrefixLength ? key.Any(character => character != '0') : key[^1] != '0');

        if (!valid)
        {
            throw new ArgumentException($"Khóa sắp xếp không hợp lệ: '{key}'.", parameterName);
        }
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

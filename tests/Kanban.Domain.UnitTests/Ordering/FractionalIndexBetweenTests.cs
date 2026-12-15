using Kanban.Domain.Ordering;

namespace Kanban.Domain.UnitTests.Ordering;

/// <summary>
/// Các test kiểm tra tính chất của khóa, không kiểm tra giá trị cụ thể, nên thuật toán nào đúng cũng qua.
/// Xếp từ dễ đến khó.
/// </summary>
public sealed class FractionalIndexBetweenTests
{
    private const int PrefixLength = 6;

    [Fact]
    public void Empty_list_gets_a_valid_key() =>
        AssertBetween(null, FractionalIndex.Between(null, null), null);

    [Theory]
    [InlineData("000001")]
    [InlineData("00000z")]
    [InlineData("000001i")]
    public void No_upper_bound_appends_to_the_end(string before) =>
        AssertBetween(before, FractionalIndex.Between(before, null), null);

    [Theory]
    [InlineData("000001", "000005")]
    [InlineData("000001", "00000z")]
    public void Uses_a_free_key_without_growing(string before, string after)
    {
        var key = FractionalIndex.Between(before, after);

        AssertBetween(before, key, after);
        Assert.Equal(PrefixLength, key.Length);
    }

    [Theory]
    [InlineData("000001", "000002")]
    [InlineData("00000z", "000010")]
    [InlineData("000zzz", "001000")]
    public void Adjacent_keys_get_a_longer_key(string before, string after) =>
        AssertBetween(before, FractionalIndex.Between(before, after), after);

    [Theory]
    [InlineData("000001", "000001i")]
    [InlineData("000001i", "000002")]
    [InlineData("000001", "0000011")]
    [InlineData("000001", "00000101")]
    [InlineData("000001z", "000002")]
    [InlineData("000001zz", "000002")]
    [InlineData("0000011", "0000012")]
    [InlineData("0000011z", "0000012")]
    [InlineData("000010", "0000101")]
    public void Keys_with_suffixes(string before, string after) =>
        AssertBetween(before, FractionalIndex.Between(before, after), after);

    // Hai khóa cách xa nhau: phần khác biệt nằm sớm, nhưng kết quả vẫn phải đủ 6 ký tự.
    [Theory]
    [InlineData("000001", "000100")]
    [InlineData("000001", "100000")]
    [InlineData("000005i", "0z0000")]
    public void Distant_keys_still_give_a_full_prefix(string before, string after) =>
        AssertBetween(before, FractionalIndex.Between(before, after), after);

    [Theory]
    [InlineData("000001")]
    [InlineData("000100")]
    [InlineData("000000i")]
    [InlineData("0000001")]
    [InlineData("00000001")]
    public void No_lower_bound_inserts_at_the_start(string after) =>
        AssertBetween(null, FractionalIndex.Between(null, after), after);

    [Theory]
    [InlineData("000002", "000001")]
    [InlineData("000001", "000001")]
    [InlineData("000001i", "000001")]
    public void Rejects_bounds_in_wrong_order(string before, string after) =>
        Assert.Throws<ArgumentException>(() => FractionalIndex.Between(before, after));

    [Theory]
    [InlineData("1", null)]
    [InlineData(null, "1")]
    [InlineData("00000A", "000010")]
    [InlineData("000001", "000002-")]
    // Không có khóa nào chen được vào, nếu không chặn thì vòng lặp chạy mãi.
    [InlineData(null, "000000")]
    [InlineData("000001", "0000010")]
    public void Rejects_invalid_keys(string? before, string? after) =>
        Assert.Throws<ArgumentException>(() => FractionalIndex.Between(before, after));

    [Fact]
    public void Repeatedly_inserting_at_the_start()
    {
        var first = FractionalIndex.After(null);
        for (var i = 0; i < 200; i++)
        {
            var key = FractionalIndex.Between(null, first);
            AssertBetween(null, key, first);
            first = key;
        }
    }

    /// <summary>
    /// Trường hợp xấu nhất: luôn chèn vào cùng một khe. Khóa buộc phải dài ra, nhưng mỗi ký tự có 36 giá trị
    /// nên chia đôi được khoảng 5 lần mới phải thêm ký tự. Lấy "số kế tiếp" thay vì lấy giữa sẽ dài ra nhanh hơn nhiều.
    /// </summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Repeatedly_inserting_in_the_same_gap_grows_slowly(bool towardsBefore)
    {
        const int inserts = 200;
        var (before, after) = ("000001", "000002");

        for (var i = 0; i < inserts; i++)
        {
            var key = FractionalIndex.Between(before, after);
            AssertBetween(before, key, after);
            (before, after) = towardsBefore ? (before, key) : (key, after);
        }

        var longest = Math.Max(before.Length, after.Length);
        Assert.True(longest <= PrefixLength + inserts / 4, $"Khóa dài {longest} ký tự sau {inserts} lần chèn.");
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void Random_inserts_keep_the_list_sorted(int seed)
    {
        // Seed cố định để lỗi nào cũng chạy lại được y hệt.
        var random = new Random(seed);
        List<string> keys = [];

        for (var i = 0; i < 3000; i++)
        {
            var index = random.Next(keys.Count + 1);
            var before = index == 0 ? null : keys[index - 1];
            var after = index == keys.Count ? null : keys[index];

            var key = FractionalIndex.Between(before, after);

            AssertBetween(before, key, after);
            keys.Insert(index, key);
        }

        Assert.Equal(keys.Order(StringComparer.Ordinal), keys);
        // Thêm card mới vào cuối vẫn phải dùng được sau khi đã kéo thả lung tung.
        Assert.True(string.CompareOrdinal(FractionalIndex.After(keys[^1]), keys[^1]) > 0);
    }

    private static void AssertBetween(string? before, string key, string? after)
    {
        var context = $"Between({before ?? "null"}, {after ?? "null"}) = '{key}'";

        Assert.True(before is null || string.CompareOrdinal(before, key) < 0, $"{context}: phải lớn hơn before.");
        Assert.True(after is null || string.CompareOrdinal(key, after) < 0, $"{context}: phải nhỏ hơn after.");
        Assert.True(key.Length >= PrefixLength, $"{context}: phải có ít nhất {PrefixLength} ký tự.");
        Assert.True(key.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'z'), $"{context}: có ký tự lạ.");
        Assert.True(key.Length == PrefixLength || key[^1] != '0', $"{context}: đuôi không được kết thúc bằng '0'.");
        Assert.True(key != "000000", $"{context}: không còn khóa nào đứng trước '000000'.");
    }
}

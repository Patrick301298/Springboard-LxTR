using Kanban.Domain.Ordering;

namespace Kanban.Domain.UnitTests.Ordering;

public sealed class FractionalIndexTests
{
    [Theory]
    [InlineData(null, "000001")]
    [InlineData("000001", "000002")]
    [InlineData("000009", "00000a")]
    [InlineData("00000z", "000010")]
    [InlineData("000001i", "000002")]
    public void After_returns_next_key(string? last, string expected) =>
        Assert.Equal(expected, FractionalIndex.After(last));

    [Fact]
    public void Appending_many_times_keeps_order_and_length()
    {
        string? last = null;
        for (var i = 0; i < 5000; i++)
        {
            var next = FractionalIndex.After(last);
            Assert.True(string.CompareOrdinal(next, last) > 0, $"'{next}' phải đứng sau '{last}'");
            Assert.Equal(6, next.Length);
            last = next;
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("1")]
    [InlineData("00000A")]
    public void After_rejects_invalid_key(string key) =>
        Assert.Throws<ArgumentException>(() => FractionalIndex.After(key));

    [Fact]
    public void After_fails_instead_of_wrapping_around() =>
        Assert.Throws<InvalidOperationException>(() => FractionalIndex.After("zzzzzz"));
}

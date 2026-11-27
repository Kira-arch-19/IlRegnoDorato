
using IlRegnoDorato.Domain.Customers.ValueObjects;

namespace IlRegnoDorato.Tests.Tests.Customers;

public class PhoneNumberTests
{
    [Theory]
    [InlineData("+393331234567", "+393331234567")]
    [InlineData("3331234567", "3331234567")]
    [InlineData("+39 333 123 4567", "+393331234567")]
    [InlineData("0039 333 1234567", "+393331234567")]
    [InlineData("+39 (333) 123-4567", "+393331234567")]
    [InlineData(" 3331234567 ", "3331234567")]
    [InlineData("333.123.4567", "3331234567")]
    [InlineData("0332534567", "0332534567")]
    public void Constructor_ShouldNormalizeValidPhoneNumber(
        string input,
        string expected)
    {
        var phone = new PhoneNumber(input);

        Assert.Equal(expected, phone.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("12345")]
    [InlineData("1234567890123456")]
    [InlineData("ABCDEF")]
    [InlineData("+39ABC123456")]
    [InlineData("++393331234567")]
    [InlineData("333+1234567")]
    [InlineData("+")]
    [InlineData("333/1234567")]
    public void Constructor_ShouldRejectInvalidPhoneNumber(
        string? value)
    {
        Assert.Throws<ArgumentException>(
            () => new PhoneNumber(value!));
    }

    [Fact]
    public void PhoneNumbers_WithSameValue_ShouldBeEqual()
    {
        var first = new PhoneNumber("+39 333 1234567");
        var second = new PhoneNumber("+393331234567");

        Assert.Equal(first, second);
    }

    [Fact]
    public void PhoneNumbers_WithDifferentValues_ShouldNotBeEqual()
    {
        var first = new PhoneNumber("3331234567");
        var second = new PhoneNumber("3337654321");

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void InternationalPrefixes_ShouldBeNormalized()
    {
        var first = new PhoneNumber("00393331234567");
        var second = new PhoneNumber("+393331234567");

        Assert.Equal(first, second);
    }

    [Fact]
    public void ToString_ShouldReturnValue()
    {
        var phone = new PhoneNumber("+393331234567");

        Assert.Equal(phone.Value, phone.ToString());
    }
}

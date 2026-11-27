
using IlRegnoDorato.Domain.Customers.ValueObjects;

namespace IlRegnoDorato.Tests.Tests.Customers;

public class EmailTests
{
    [Fact]
    public void Constructor_ShouldCreateValidEmail()
    {
        var email = new Email("mario@example.com");

        Assert.Equal("mario@example.com", email.Value);
    }

    [Fact]
    public void Constructor_ShouldTrimWhitespace()
    {
        var email = new Email("  mario@example.com  ");

        Assert.Equal("mario@example.com", email.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("invalid")]
    [InlineData("mario@")]
    [InlineData("@example.com")]
    [InlineData("mario@@example.com")]
    [InlineData("Mario <mario@example.com>")]
    public void Constructor_ShouldRejectInvalidEmail(string? value)
    {
        Assert.Throws<ArgumentException>(
            () => new Email(value!));
    }

    [Fact]
    public void Constructor_ShouldRejectTooLongEmail()
    {
        string value = new string('a', 250) + "@example.com";

        Assert.Throws<ArgumentException>(
            () => new Email(value));
    }

    [Fact]
    public void Emails_WithSameValue_ShouldBeEqual()
    {
        var first = new Email("mario@example.com");
        var second = new Email("mario@example.com");

        Assert.Equal(first, second);
        Assert.True(first == second);
    }

    [Fact]
    public void Emails_WithDifferentValues_ShouldNotBeEqual()
    {
        var first = new Email("mario@example.com");
        var second = new Email("luigi@example.com");

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Emails_WithNormalizedValues_ShouldBeEqual()
    {
        var first = new Email(" mario@example.com ");
        var second = new Email("mario@example.com");

        Assert.Equal(first, second);
    }

    [Fact]
    public void ToString_ShouldReturnValue()
    {
        var email = new Email("mario@example.com");

        Assert.Equal(email.Value, email.ToString());
    }
}

using FormLab.Api.Features.Profiles;

namespace FormLab.Api.Tests;

public sealed class ProfileValidatorTests
{
    private static readonly DateOnly FixedDate = new(2024, 6, 15);

    [Fact]
    public void Valid_request_has_no_errors()
    {
        var result = CreateValidator().Validate(ValidRequest());

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(2, false)]
    [InlineData(3, true)]
    [InlineData(20, true)]
    [InlineData(21, false)]
    public void Nickname_length_boundaries(int length, bool expected)
    {
        var request = ValidRequest() with { Nickname = new string('a', length) };

        Assert.Equal(expected, CreateValidator().Validate(request).IsValid);
    }

    [Fact]
    public void Nickname_with_a_bad_character_is_invalid()
    {
        var request = ValidRequest() with { Nickname = "nova!" };

        Assert.False(CreateValidator().Validate(request).IsValid);
    }

    [Fact]
    public void Email_with_a_bad_format_is_invalid()
    {
        var request = ValidRequest() with { Email = "nova.example.com" };

        Assert.False(CreateValidator().Validate(request).IsValid);
    }

    [Fact]
    public void Email_of_254_characters_is_valid()
    {
        var request = ValidRequest() with { Email = EmailOfLength(254) };

        Assert.True(CreateValidator().Validate(request).IsValid);
    }

    [Fact]
    public void Email_of_255_characters_is_invalid()
    {
        var request = ValidRequest() with { Email = EmailOfLength(255) };

        Assert.False(CreateValidator().Validate(request).IsValid);
    }

    [Theory]
    [InlineData("061234567", false)]
    [InlineData("0612345678", true)]
    [InlineData("06123456789", false)]
    [InlineData("+33612345678", true)]
    [InlineData("06123456a8", false)]
    public void Phone_boundaries(string phone, bool expected)
    {
        var request = ValidRequest() with { Phone = phone };

        Assert.Equal(expected, CreateValidator().Validate(request).IsValid);
    }

    [Fact]
    public void Birthday_of_tomorrow_is_invalid()
    {
        var request = ValidRequest() with { Birthday = FixedDate.AddDays(1) };

        Assert.False(CreateValidator().Validate(request).IsValid);
    }

    [Fact]
    public void Birthday_of_today_is_valid()
    {
        var request = ValidRequest() with { Birthday = FixedDate };

        Assert.True(CreateValidator().Validate(request).IsValid);
    }

    [Fact]
    public void Birthday_that_is_missing_is_invalid()
    {
        var request = ValidRequest() with { Birthday = null };

        Assert.False(CreateValidator().Validate(request).IsValid);
    }

    [Fact]
    public void Birthday_of_january_1_1900_is_valid()
    {
        var request = ValidRequest() with { Birthday = new DateOnly(1900, 1, 1) };

        Assert.True(CreateValidator().Validate(request).IsValid);
    }

    [Fact]
    public void Birthday_of_december_31_1899_is_invalid()
    {
        var request = ValidRequest() with { Birthday = new DateOnly(1899, 12, 31) };

        Assert.False(CreateValidator().Validate(request).IsValid);
    }

    [Theory]
    [InlineData("12345", false)]
    [InlineData("123456", true)]
    [InlineData("1234567", false)]
    [InlineData("12345a", false)]
    public void Code_boundaries(string code, bool expected)
    {
        var request = ValidRequest() with { Code = code };

        Assert.Equal(expected, CreateValidator().Validate(request).IsValid);
    }

    private static ProfileValidator CreateValidator() =>
        new(new FixedTimeProvider(FixedDate));

    private static ProfileRequest ValidRequest() => new(
        Nickname: "nova",
        Email: "nova@example.com",
        Phone: "+33123456789",
        Birthday: new DateOnly(1998, 4, 12),
        Code: "123456");

    private static string EmailOfLength(int length)
    {
        const string domain = "@example.com";
        return new string('a', length - domain.Length) + domain;
    }

    private sealed class FixedTimeProvider(DateOnly today) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() =>
            new(today.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
    }
}

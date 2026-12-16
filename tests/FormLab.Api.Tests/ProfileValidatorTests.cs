using FormLab.Api.Data;
using FormLab.Api.Features.Profiles;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace FormLab.Api.Tests;

public sealed class ProfileValidatorTests : IDisposable
{
    private static readonly DateOnly FixedDate = new(2024, 6, 15);
    private readonly List<SqliteConnection> _connections = [];

    [Fact]
    public async Task Valid_request_has_no_errors()
    {
        var result = await CreateValidator().ValidateAsync(ValidRequest());

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(2, false)]
    [InlineData(3, true)]
    [InlineData(20, true)]
    [InlineData(21, false)]
    public async Task Nickname_length_boundaries(int length, bool expected)
    {
        var request = ValidRequest() with { Nickname = new string('a', length) };

        Assert.Equal(expected, (await CreateValidator().ValidateAsync(request)).IsValid);
    }

    [Fact]
    public async Task Nickname_with_a_bad_character_is_invalid()
    {
        var request = ValidRequest() with { Nickname = "nova!" };

        Assert.False((await CreateValidator().ValidateAsync(request)).IsValid);
    }

    [Fact]
    public async Task Email_with_a_bad_format_is_invalid()
    {
        var request = ValidRequest() with { Email = "nova.example.com" };

        Assert.False((await CreateValidator().ValidateAsync(request)).IsValid);
    }

    [Fact]
    public async Task Email_of_254_characters_is_valid()
    {
        var request = ValidRequest() with { Email = EmailOfLength(254) };

        Assert.True((await CreateValidator().ValidateAsync(request)).IsValid);
    }

    [Fact]
    public async Task Email_of_255_characters_is_invalid()
    {
        var request = ValidRequest() with { Email = EmailOfLength(255) };

        Assert.False((await CreateValidator().ValidateAsync(request)).IsValid);
    }

    [Fact]
    public async Task Email_already_in_the_table_is_invalid()
    {
        var validator = CreateValidator(existingEmail: "nova@example.com");

        var result = await validator.ValidateAsync(ValidRequest());

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task Email_uniqueness_ignores_case()
    {
        var validator = CreateValidator(existingEmail: "NOVA@example.com");

        var result = await validator.ValidateAsync(ValidRequest());

        Assert.False(result.IsValid);
    }

    [Theory]
    [InlineData("061234567", false)]
    [InlineData("0612345678", true)]
    [InlineData("06123456789", false)]
    [InlineData("+33612345678", true)]
    [InlineData("06123456a8", false)]
    public async Task Phone_boundaries(string phone, bool expected)
    {
        var request = ValidRequest() with { Phone = phone };

        Assert.Equal(expected, (await CreateValidator().ValidateAsync(request)).IsValid);
    }

    [Fact]
    public async Task Birthday_of_tomorrow_is_invalid()
    {
        var request = ValidRequest() with { Birthday = FixedDate.AddDays(1) };

        Assert.False((await CreateValidator().ValidateAsync(request)).IsValid);
    }

    [Fact]
    public async Task Birthday_of_today_is_valid()
    {
        var request = ValidRequest() with { Birthday = FixedDate };

        Assert.True((await CreateValidator().ValidateAsync(request)).IsValid);
    }

    [Fact]
    public async Task Birthday_that_is_missing_is_invalid()
    {
        var request = ValidRequest() with { Birthday = null };

        Assert.False((await CreateValidator().ValidateAsync(request)).IsValid);
    }

    [Fact]
    public async Task Birthday_of_january_1_1900_is_valid()
    {
        var request = ValidRequest() with { Birthday = new DateOnly(1900, 1, 1) };

        Assert.True((await CreateValidator().ValidateAsync(request)).IsValid);
    }

    [Fact]
    public async Task Birthday_of_december_31_1899_is_invalid()
    {
        var request = ValidRequest() with { Birthday = new DateOnly(1899, 12, 31) };

        Assert.False((await CreateValidator().ValidateAsync(request)).IsValid);
    }

    [Theory]
    [InlineData("12345", false)]
    [InlineData("123456", true)]
    [InlineData("1234567", false)]
    [InlineData("12345a", false)]
    public async Task Code_boundaries(string code, bool expected)
    {
        var request = ValidRequest() with { Code = code };

        Assert.Equal(expected, (await CreateValidator().ValidateAsync(request)).IsValid);
    }

    public void Dispose()
    {
        foreach (var connection in _connections)
        {
            connection.Dispose();
        }
    }

    private ProfileValidator CreateValidator(string? existingEmail = null)
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        _connections.Add(connection);

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        var db = new AppDbContext(options);
        db.Database.EnsureCreated();

        if (existingEmail is not null)
        {
            db.Profiles.Add(new Profile
            {
                Nickname = "taken",
                Email = existingEmail,
                Phone = "+33123456789",
                Birthday = new DateOnly(1990, 1, 1)
            });
            db.SaveChanges();
        }

        return new ProfileValidator(new FixedTimeProvider(FixedDate), db);
    }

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

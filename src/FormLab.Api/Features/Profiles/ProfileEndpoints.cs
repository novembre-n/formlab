using FormLab.Api.Data;
using FormLab.Api.Infrastructure;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace FormLab.Api.Features.Profiles;

public static class ProfileEndpoints
{
    public static void MapProfileEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/profiles", CreateProfile)
            .AddEndpointFilter<ValidationFilter<ProfileRequest>>();

        app.MapGet("/api/profiles", GetProfiles);
    }

    private static async Task<IResult> CreateProfile(
        ProfileRequest request,
        AppDbContext db,
        CancellationToken cancellationToken)
    {
        var profile = new Profile
        {
            Nickname = request.Nickname,
            Email = request.Email,
            Phone = request.Phone,
            Birthday = request.Birthday!.Value
            };

        db.Profiles.Add(profile);

        
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteErrorCode: 19 })
        {
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
                  {
                    ["email"] = ["The email is already in use."]
                  });
        }

        return TypedResults.Created($"/api/profiles/{profile.Id}", new { id = profile.Id });
    }

    private static async Task<IResult> GetProfiles(
        AppDbContext db,
        CancellationToken cancellationToken)
    {
        var profiles = await db.Profiles
            .OrderByDescending(profile => profile.CreatedAt)
            .Select(profile => new
                    {
                        profile.Id,
                        profile.Nickname,
                        profile.Email,
                        profile.Phone,
                        profile.Birthday
                        })
            .ToListAsync(cancellationToken);

        return TypedResults.Ok(profiles);
    }
}

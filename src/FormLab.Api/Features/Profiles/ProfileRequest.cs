namespace FormLab.Api.Features.Profiles;

public sealed record ProfileRequest(
    string Nickname,
    string Email,
    string Phone,
    DateOnly? Birthday,
    string Code);

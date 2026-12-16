namespace FormLab.Api.Data;

public sealed class Profile
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public required string Nickname { get; set; }
    public required string Email { get; set; }
    public required string Phone { get; set; }
    public DateOnly Birthday { get; set; }  
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

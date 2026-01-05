namespace Domain.Entities;

public class User
{
    public string? Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string FavoriteBreed { get; set; } = string.Empty;
    public string Avatar { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

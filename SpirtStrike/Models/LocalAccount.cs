namespace SpirtStrike.Models;

public sealed class LocalAccount
{
    public string Username { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string PasswordSalt { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Rank { get; set; } = "Rookie";
    public int Rating { get; set; }
    public int Wins { get; set; }
    public int Losses { get; set; }
    public List<string> Friends { get; set; } = new();
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

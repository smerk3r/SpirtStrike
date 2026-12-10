namespace SpirtStrike.Models;

public sealed class PlayerProfile
{
    public string Username { get; set; } = "Player";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int TotalSessions { get; set; }
    public int TotalTrainingSeconds { get; set; }
    public string Rank { get; set; } = "Rookie";
}
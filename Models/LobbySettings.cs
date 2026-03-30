namespace klottr.Models;

public class LobbySettings
{
    public int Rounds { get; set; } = 3;
    public TimeSpan RoundTime { get; set; } = TimeSpan.FromMinutes(1);
    public int MaxPlayers { get; init; } = 10;
}

namespace klottr.Models;

public class Lobby
{
    public Guid Id { get; init; }
    public Player Owner { get; init; }
    public LobbySettings Settings { get; private set; }

    private readonly Dictionary<Guid, Player> _players;
    public IReadOnlyCollection<Player> Players  => _players.Values;

    public Lobby(Player owner, LobbySettings settings)
    {
        Id = Guid.NewGuid();
        Owner = owner;
        Settings = settings;
        _players = new Dictionary<Guid, Player>();
    }

    public bool AddPlayer(Player player) => _players.TryAdd(player.Id, player);
    
    public bool RemovePlayer(Player player) => _players.Remove(player.Id);
    
    public Player? GetPlayer(Guid playerId) => _players.GetValueOrDefault(playerId);
}

namespace PisaDeck.Plugin;

public enum Area { Deck, Friendly, Opponent, Status }
public sealed record Row(Area Area, string Id, string Name, int? Cost, int Count);
public sealed record Mark(Area Area, string Id, string Label);
public interface IPlugin
{
    void Initialize(string settingsDirectory) { }
    void OnStart() { }
    IEnumerable<Mark> OnChanged(IReadOnlyList<Row> rows);
    void OnEnd() { }
    void Shutdown() { }
}

public sealed record HandCard(string Id, int? Cost);
public sealed record MatchStats(int Drawn, int Played, int Destroyed, IReadOnlyList<HandCard> Hand);

// Contract 2 delivers cumulative counts so a skipped snapshot never loses events.
public interface IMatchPlugin : IPlugin
{
    IEnumerable<Mark> OnMatch(IReadOnlyList<Row> rows, MatchStats stats);
    IEnumerable<Mark> IPlugin.OnChanged(IReadOnlyList<Row> rows) => [];
}

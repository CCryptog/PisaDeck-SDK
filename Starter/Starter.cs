using PisaDeck.Plugin;

namespace PisaStarter;

public sealed class Starter : IPlugin
{
    // Mark cards for which at least two copies remain in the player's deck.
    public IEnumerable<Mark> OnChanged(IReadOnlyList<Row> rows) =>
        rows.Where(row => row.Area == Area.Deck && row.Id.Length > 0 && row.Count >= 2)
            .Select(row => new Mark(row.Area, row.Id, "多张"));
}

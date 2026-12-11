namespace LolUseCasesApp.Champions.DataDragon;

public sealed record DataDragonChampionData(
    int RiotId,
    string KeyName,
    string Name,
    string Title
);

public interface IChampionDataDragonClient
{
    Task<IReadOnlyList<DataDragonChampionData>> GetChampionsAsync(
        string locale = "fr_FR",
        CancellationToken cancellationToken = default);
}

using System.Net.Http.Json;
using System.Text.Json.Serialization;
using LolUseCasesApp.Champions.DataDragon;

namespace LolInfrastructuresApp.DataDragon;

public sealed class RiotChampionDataDragonClient : IChampionDataDragonClient
{
    private readonly HttpClient _httpClient;

    public RiotChampionDataDragonClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IReadOnlyList<DataDragonChampionData>> GetChampionsAsync(
        string locale = "fr_FR",
        CancellationToken cancellationToken = default)
    {
        var versions = await _httpClient.GetFromJsonAsync<List<string>>(
            "https://ddragon.leagueoflegends.com/api/versions.json",
            cancellationToken);

        var latestVersion = versions?.FirstOrDefault()
            ?? throw new InvalidOperationException("Impossible de récupérer la version Data Dragon.");

        var url = $"https://ddragon.leagueoflegends.com/cdn/{latestVersion}/data/{locale}/champion.json";
        var payload = await _httpClient.GetFromJsonAsync<DataDragonChampionResponse>(
            url,
            cancellationToken);

        if (payload?.Data is null)
            return [];

        var result = new List<DataDragonChampionData>(payload.Data.Count);

        foreach (var dto in payload.Data.Values)
        {
            if (!int.TryParse(dto.Key, out var riotId))
                continue;

            result.Add(new DataDragonChampionData(
                RiotId: riotId,
                KeyName: dto.Id,
                Name: dto.Name,
                Title: dto.Title
            ));
        }

        return result;
    }

    private sealed record DataDragonChampionResponse(
        [property: JsonPropertyName("data")] Dictionary<string, DataDragonChampionDto>? Data
    );

    private sealed record DataDragonChampionDto(
        [property: JsonPropertyName("id")] string Id,
        [property: JsonPropertyName("key")] string Key,
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("title")] string Title
    );
}

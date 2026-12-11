
using LolDomainApp.Models;
using LolUseCasesApp.Champions.DataDragon;
using LolUseCasesApp.Champions.Repositories;

namespace LolUseCasesApp.Champions.UseCases;

public sealed class SyncChampionsFromDataDragonUseCase
{
    private readonly IChampionDataDragonClient _dataDragonClient;
    private readonly IChampionRepository _championRepository; // Adapte au nom de ton interface repo

    public SyncChampionsFromDataDragonUseCase(
        IChampionDataDragonClient dataDragonClient,
        IChampionRepository championRepository)
    {
        _dataDragonClient = dataDragonClient;
        _championRepository = championRepository;
    }

    public async Task<int> ExecuteAsync(
        string locale = "fr_FR",
        CancellationToken cancellationToken = default)
    {
        var remoteChampions = await _dataDragonClient.GetChampionsAsync(locale, cancellationToken);
        var existingChampions = await _championRepository.GetAllAsync(cancellationToken);

        var existingByRiotId = existingChampions.ToDictionary(c => c.RiotId);
        var syncedCount = 0;

        foreach (var item in remoteChampions)
        {
            if (existingByRiotId.TryGetValue(item.RiotId, out var existing))
            {
                // Mise à jour des infos Data Dragon sans écraser la vidéo personnalisée
                existing.Name = item.Name;
                existing.Title = item.Title;
                await _championRepository.UpdateAsync(existing, cancellationToken);
            }
            else
            {
                var champion = new Champion
                {
                    RiotId = item.RiotId,
                    Name = item.Name,
                    Title = item.Title,
                    Image = $"https://ddragon.leagueoflegends.com/cdn/img/champion/splash/{item.KeyName}_0.jpg"
                };
                await _championRepository.AddAsync(champion, cancellationToken);
            }

            syncedCount++;
        }

        
        return syncedCount;
    }
}

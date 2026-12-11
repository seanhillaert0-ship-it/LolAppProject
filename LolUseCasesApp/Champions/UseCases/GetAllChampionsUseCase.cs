using LolUseCasesApp.Champions.Dtos;
using LolUseCasesApp.Champions.Mappers;
using LolUseCasesApp.Champions.Repositories;

namespace LolUseCasesApp.Champions.UseCases
{
    public class GetAllChampionsUseCase
    {
        private readonly IChampionRepository _championRepository;

        public GetAllChampionsUseCase(IChampionRepository championRepository)
        {
            _championRepository = championRepository;
        }

        public async Task<List<ChampionDto>> ExecuteAsync(CancellationToken cancellationToken = default)
        {
            var champions = await _championRepository.GetAllAsync(cancellationToken);
            return champions.Select(ChampionMapper.ToDto).ToList();
        }
    }
}

 

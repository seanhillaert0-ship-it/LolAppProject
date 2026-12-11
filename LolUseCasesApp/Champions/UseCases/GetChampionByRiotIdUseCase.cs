using LolUseCasesApp.Champions.Dtos;
using LolUseCasesApp.Champions.Mappers;
using LolUseCasesApp.Champions.Repositories;

namespace LolUseCasesApp.Champions.UseCases
{
    public class GetChampionByRiotIdUseCase
    {
        private readonly IChampionRepository _championRepository;

        public GetChampionByRiotIdUseCase(IChampionRepository championRepository)
        {
            _championRepository = championRepository;
        }
        public async Task<ChampionDto?> ExecuteAsync(int riotId, CancellationToken cancellationToken = default)
        {
            var champion = await _championRepository.GetByRiotIdAsync(riotId, cancellationToken);
            if (champion == null)
            {
                return null;
            }
            return ChampionMapper.ToDto(champion);
        }
    }
}

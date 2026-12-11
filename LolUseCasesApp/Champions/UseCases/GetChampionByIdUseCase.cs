using LolUseCasesApp.Champions.Dtos;
using LolUseCasesApp.Champions.Mappers;
using LolUseCasesApp.Champions.Repositories;

namespace LolUseCasesApp.Champions.UseCases
{
    public class GetChampionByIdUseCase
    {
        private readonly IChampionRepository _championRepository;

        public GetChampionByIdUseCase(IChampionRepository championRepository)
        {
            _championRepository = championRepository;
        }
        public async Task<ChampionDto?> ExecuteAsync(int id, CancellationToken cancellationToken = default)
        {
            var champion = await _championRepository.GetByIdAsync(id, cancellationToken);
            if (champion == null)
            {
                return null;
            }
            return ChampionMapper.ToDto(champion);
        }   
    }
}

using LolUseCasesApp.Champions.Repositories;

namespace LolUseCasesApp.Champions.UseCases
{
    public class UpdateChampionVideoUseCase
    {
        private readonly IChampionRepository _championRepository;

        public UpdateChampionVideoUseCase(IChampionRepository championRepository)
        {
            _championRepository = championRepository;
        }
        public async Task<bool> ExecuteAsync(int championId, string? urlVideo, CancellationToken cancellationToken = default)
        {
            var champion = await _championRepository.GetByIdAsync(championId, cancellationToken);
            if (champion == null)
            {
                return false;
            }
            champion.UrlVideo = urlVideo;
            await _championRepository.UpdateAsync(champion, cancellationToken);
            return true;
        }
    }
}

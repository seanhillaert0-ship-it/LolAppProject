using LolDomainApp.Models;
namespace LolUseCasesApp.Champions.Repositories
{
    public interface IChampionRepository
    {
        public Task<List<Champion>> GetAllAsync(CancellationToken cancellationToken = default);
        public Task<Champion?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        public Task<Champion?> GetByRiotIdAsync(int riotId, CancellationToken cancellationToken = default);
        public Task<Champion> AddAsync(Champion champion, CancellationToken cancellationToken = default);
        public Task<Champion> UpdateAsync(Champion champion, CancellationToken cancellationToken = default);
        public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
        
    }
}

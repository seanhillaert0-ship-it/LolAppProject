
using LolDomainApp.Models;
using LolUseCasesApp.Champions.Repositories;
using Microsoft.EntityFrameworkCore;

namespace LolInfrastructuresApp.Champions.Repositories
{
    public class ChampionRepository : IChampionRepository
    {
        private readonly LolDbContext _dbContext;
        public ChampionRepository(LolDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<List<Champion>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.Champions.AsNoTracking().ToListAsync(cancellationToken);
        }
        public async Task<Champion?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Champions.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        }
        public async Task<Champion?> GetByRiotIdAsync(int riotId, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Champions.AsNoTracking().FirstOrDefaultAsync(c => c.RiotId == riotId, cancellationToken);
        }
        public async Task<Champion> AddAsync(Champion champion, CancellationToken cancellationToken = default)
        {
            _dbContext.Champions.Add(champion);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return champion;
        }
        public async Task<Champion> UpdateAsync(Champion champion, CancellationToken cancellationToken = default)
        {
            _dbContext.Champions.Update(champion);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return champion;
        }
        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var champion = await _dbContext.Champions.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
            if (champion == null)
            {
                return false;
            }
            _dbContext.Champions.Remove(champion);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }

    }
}

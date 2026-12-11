using Microsoft.EntityFrameworkCore;
using LolDomainApp.Models;
namespace LolInfrastructuresApp
{
    public class LolDbContext : DbContext
    {

        public DbSet<Champion> Champions => Set<Champion>();
        public LolDbContext(DbContextOptions<LolDbContext> options) : base(options)
        {

        }
        

    }
}
    
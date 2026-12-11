using LolDomainApp.Models;
using LolUseCasesApp.Champions.Dtos;

namespace LolUseCasesApp.Champions.Mappers
{
    public class ChampionMapper
    {
        public static ChampionDto ToDto(Champion champion)
        {
            return new ChampionDto
            {
                Id = champion.Id,
                RiotId = champion.RiotId,
                Name = champion.Name,
                Title = champion.Title,
                Description = champion.Description,
                Image = champion.Image,
                Role = champion.Role,
                Difficulty = champion.Difficulty,
                UrlVideo = champion.UrlVideo
            };
        }
    }
}

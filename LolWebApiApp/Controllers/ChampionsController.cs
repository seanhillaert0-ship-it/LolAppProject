using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LolUseCasesApp.Champions.UseCases;
using Microsoft.IdentityModel.Tokens;
namespace LolWebApiApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChampionsController : ControllerBase
    {
        private readonly GetChampionByIdUseCase _getChampionByIdUseCase;
        private readonly GetChampionByRiotIdUseCase _getChampionByRiotIdUseCase;
        private readonly UpdateChampionVideoUseCase _updateChampionVideoUseCase;
        private readonly GetAllChampionsUseCase _getAllChampionsUseCase;
        private readonly SyncChampionsFromDataDragonUseCase _syncChampionsFromDataDragonUseCase;
        public ChampionsController(GetChampionByIdUseCase getChampionByIdUseCase,
            GetChampionByRiotIdUseCase getChampionByRiotIdUseCase,
            UpdateChampionVideoUseCase updateChampionVideoUseCase,
            GetAllChampionsUseCase getAllChampionsUseCase,
            SyncChampionsFromDataDragonUseCase syncChampionsFromDataDragonUseCase)
        {
            _getChampionByIdUseCase = getChampionByIdUseCase;
            _getChampionByRiotIdUseCase = getChampionByRiotIdUseCase;
            _updateChampionVideoUseCase = updateChampionVideoUseCase;
            _getAllChampionsUseCase = getAllChampionsUseCase;
            _syncChampionsFromDataDragonUseCase = syncChampionsFromDataDragonUseCase;
        }
        [HttpGet]
        public async Task<IActionResult> GetChampions()
        {
            var champions = await _getAllChampionsUseCase.ExecuteAsync();
            if (champions == null)
            {
                return NotFound();
            }
            return Ok(champions);
        }

        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetChampion(int id)
        {
            var champion = await _getChampionByIdUseCase.ExecuteAsync(id);
            if (champion == null)
            {
                return NotFound();
            }
            return Ok(champion);
        }
        [HttpGet("riot/{riotId}")]
        public async Task<IActionResult> GetChampionByRiotId(int riotId)
        {
            var champion = await _getChampionByRiotIdUseCase.ExecuteAsync(riotId);
            if (champion == null)
            {
                return NotFound();
            }
            return Ok(champion);
        }
        [HttpPatch("{id}/video")]
        public async Task<IActionResult> UpdateChampionVideo(int id, [FromBody] string videoUrl)
        {
            if (string.IsNullOrWhiteSpace(videoUrl))
            {
                return BadRequest("Video URL cannot be null or empty.");
            }
            var updatedvideoChampion = await _updateChampionVideoUseCase.ExecuteAsync(id, videoUrl);
            if (updatedvideoChampion == null)
            {
                return NotFound();
            }
            return Ok(updatedvideoChampion);
        }
        [HttpPost("sync")]
        public async Task<IActionResult> SyncChampions(
        [FromQuery] string locale = "fr_FR",
         CancellationToken cancellationToken = default)
        {
            var count = await _syncChampionsFromDataDragonUseCase.ExecuteAsync(locale, cancellationToken);
            return Ok(new { importedOrUpdated = count, locale });

            
        }


    }
}

using BusinessLayer.Abstract;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace LeaderboardWebAPI.Controllers
{
    [Route("api/[action]")]
    [ApiController]
    public class PlayerController :ControllerBase
    {
        private readonly IPlayerService _playerService;
        public PlayerController(IPlayerService playerService)
        {
            _playerService = playerService;
        }
        [HttpGet]
        public ActionResult<List<Player>> GetPlayers()
        {
            var players =  _playerService.TGetAll();
            return Ok(players);
        }

        [HttpPost]
        public ActionResult AddPlayer(Player player)
        {
            _playerService.TInsert(player);
            return Ok();
        }

        [HttpGet]
        public ActionResult<List<Player>> GetByScoreDesc()
        {
            var players = _playerService.TGetAllByScoreDesc();
            return Ok(players);
        }

        [HttpGet]
        public ActionResult<LeaderboardResultDto> GetLeaderboard()
        {
            var result = _playerService.GetLeaderboardSummary();
            return Ok(result);
        }
    }
}

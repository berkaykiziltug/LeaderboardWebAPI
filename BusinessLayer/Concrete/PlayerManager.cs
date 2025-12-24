using BusinessLayer.Abstract;
using DataAccessLayer.Abstract;
using EntityLayer.Concrete;

namespace BusinessLayer.Concrete
{
    public class PlayerManager : IPlayerService
    {
        private readonly IPlayerDal _playerDal;
        public PlayerManager(IPlayerDal playerDal)
        {
            _playerDal = playerDal;
        }

        public LeaderboardResultDto GetLeaderboardSummary()
        {
            var players = _playerDal.GetAll();
            var averageScore = players.Average(p => p.PlayerScore);
            var maxScore = players.Max(p => p.PlayerScore);
            var leaderboard = players.OrderByDescending(p => p.PlayerScore).ToList();

            //Yeni dto olusturmamin sebebi icerisinde player listesi olmasi.
            return new LeaderboardResultDto
            {
                AverageScore = averageScore,
                MaxScore = maxScore,
                Leaderboard = leaderboard
            };
        }

        public void TDelete(Player entity)
        {
            _playerDal.Delete(entity);
        }

        public List<Player> TGetAll()
        {
            return _playerDal.GetAll();
        }

        public List<Player> TGetAllByScoreDesc()
        {
            return _playerDal.GetAll().OrderByDescending(p => p.PlayerScore).ToList();
        }

        public Player TGetById(int id)
        {
            return _playerDal.GetById(id);
        }

        public void TInsert(Player entity)
        {
            _playerDal.Insert(entity);  
        }

        public void TUpdate(Player entity)
        {
            _playerDal.Update(entity);
        }
        
    }
}


public class LeaderboardResultDto
{
    public double AverageScore { get; set; }
    public int MaxScore { get; set; }
    public List<Player> Leaderboard { get; set; }
}
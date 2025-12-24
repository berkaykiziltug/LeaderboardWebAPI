using EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLayer.Abstract
{
    public interface IPlayerService : IGenericService<Player>
    {
        public List<Player> TGetAllByScoreDesc();

        public LeaderboardResultDto GetLeaderboardSummary();
    }
}

//bir sey yazmazsan basina erisilebilirligi internal (bu ne arastir) olur. Bir de sealed.
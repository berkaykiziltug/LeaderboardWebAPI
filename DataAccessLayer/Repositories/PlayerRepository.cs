using DataAccessLayer.Abstract;
using DataAccessLayer.Context;
using EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer.Repositories
{
    public class PlayerRepository : GenericRepository<Player>, IPlayerDal
    {
        public PlayerRepository(LeaderboardContext context) : base(context)
        {
        }
    }
}

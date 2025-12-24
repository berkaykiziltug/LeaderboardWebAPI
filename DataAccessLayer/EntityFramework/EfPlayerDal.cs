using DataAccessLayer.Abstract;
using DataAccessLayer.Context;
using DataAccessLayer.Repositories;
using EntityLayer.Concrete;

namespace DataAccessLayer.EntityFramework
{
    public class EfPlayerDal : GenericRepository<Player>, IPlayerDal
    {
        public EfPlayerDal(LeaderboardContext context) : base(context)
        {

        }
    }
}

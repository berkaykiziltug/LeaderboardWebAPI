using EntityLayer.Concrete;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer.Context
{
    public class LeaderboardContext:DbContext
    {
        public LeaderboardContext(DbContextOptions<LeaderboardContext> options)
           : base(options)
        {
        }
        public DbSet< Player> Players { get; set; }
    }
}

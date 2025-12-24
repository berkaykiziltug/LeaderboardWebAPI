using System;
using System.Collections.Generic;
using System.Text;

namespace EntityLayer.Concrete
{
    public class Player
    {
        public int PlayerId { get; set; }
        public  string PlayerName { get; set; }
        public string PlayerSurname { get; set; }
        public string  PlayerCity { get; set; }
        public int PlayerScore { get; set; }
    }
}

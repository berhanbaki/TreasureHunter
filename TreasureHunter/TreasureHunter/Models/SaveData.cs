using System;
using System.Collections.Generic;


namespace TreasureHunter.Models
{
    public class SaveData
    {
        public string Name { get; set; }
        public int Health { get;  set; }
        public int Score { get;  set; }
        public int TreasureFound { get;  set; }
        public int Row { get; set; }
        public int Column { get;  set; }
        public char[] Grid { get; set; }
        public char[] VisibleGrid { get; set; }
        public bool[] DugGrid { get; set; }
        public List<Mine> Mines { get; set; }
    }
}
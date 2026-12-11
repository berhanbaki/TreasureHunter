using System;
using System.Collections.Generic;
using System.Text;

namespace TreasureHunter.Models
{
   public class Treasure
    {
        public string Name { get; private set; }
        public int Points { get; private set; }
        public bool IsFound { get; private set; }
        public Treasure ( string name , int points)
        {
            Name = name;
            Points = points;
            IsFound = false;
        }
        public void Find()
        {
            if (IsFound == false)
            {
                IsFound = true;
            } 
            else
            {
                return;
            }
        }

    }
}

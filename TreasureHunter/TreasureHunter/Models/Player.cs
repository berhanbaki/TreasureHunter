using System;
using System.Collections.Generic;
using System.Text;

namespace TreasureHunter.Models
{
    public class Player
    {
        public string Name { get;  private set; }
        public int Health { get; private set; }
        public int Score { get; private set; }
        public int TreasureFound { get; private set; }

        public Player(string name)
        {
            Name = name;
            Health = 100;
            Score = 0;
            TreasureFound = 0;
        }
        public bool TakeDamage(int damage){
            if (damage <= 0)
            {
                return false;
            }
            if(Health<=0)
            {
                return false;
            }
            else
            {
                Health -= damage;
                Health = Math.Max(Health, 0);
                if(Health == 0)
                { 
                    return false;
                }
                else
                {
                    return true;
                }
            }
        }
        public void AddScore(int points)
        {
            Score += points;
        }
        public  void FindTreasure()
        {
            TreasureFound+= 1;
        }
        

    }
}

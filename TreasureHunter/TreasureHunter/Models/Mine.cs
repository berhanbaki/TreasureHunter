using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace TreasureHunter.Models
{
    public class Mine
    {
        public int Damage{get; private set;}  
        public bool IsExploded { get; private set; }
        public Mine(int damage)
        {
            Damage = damage;
            IsExploded = false;
        }
        public void Explode()
        {
            if (IsExploded == false)
            {
                IsExploded = true;
            }
            else
            {
                return;
            }
        }
        
    }
}

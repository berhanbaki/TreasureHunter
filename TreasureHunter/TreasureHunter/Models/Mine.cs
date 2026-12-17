using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Contracts;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using TreasureHunter.Models;
using System.Text.Json.Serialization;

namespace TreasureHunter.Models
{
    public class Mine
    {
        public int Damage{get; private set;}
        public int Row { get; private set; }
        public int Column { get; private set; }
        public bool IsExploded { get; private set; }
        public Mine(int damage,int row,int column)
        {
            Damage = damage;
            IsExploded = false;
            Row = row;
            Column = column;
        }
        [JsonConstructor]
        public Mine(int damage,int row,int column,bool isExploded)
        {
            Damage = damage;
            Row = row;
            Column = column;
            IsExploded = isExploded;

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

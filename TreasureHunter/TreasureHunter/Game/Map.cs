using System;
using System.Collections.Generic;
using System.Text;

namespace TreasureHunter.Game
{
    public class Map
    {
        private const int Rows = 20;
        private const int Columns = 20;
        private char[,] grid;
        public Map()
        {
            grid = new char[Rows, Columns];
            for(int row = 0; row < Rows; row++)
            {
                for (int col = 0; col < Columns; col++)
                {
                    grid[row, col] = '#';

                }
            }
        }
        public void Display()
        {
            for(int row=0; row < Rows; row++)
            {
                Console.SetCursorPosition(40, 5 + row);
                for (int col=0; col < Columns; col++)
                {
                    Console.Write(grid[row, col] + " ");
                }
                
                Console.WriteLine();
                
            }

        }

    }
}

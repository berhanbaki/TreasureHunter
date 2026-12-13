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
        private char[,] visibleGrid;
        private Random random = new Random();

        public Map()
        {
            grid = new char[Rows, Columns];
            visibleGrid = new char[Rows, Columns];

            for (int row = 0; row < Rows; row++)
            {
                for (int col = 0; col < Columns; col++)
                {
                    grid[row, col] = '#';
                    visibleGrid[row,col]= '#';
                }
            }
            visibleGrid[0, 0] = '@';
            grid[0,0]= 'S';

            PlaceRandomSymbol('$', 30);
            PlaceRandomSymbol('X', 30);
        }

        private void PlaceRandomSymbol(char symbol, int count)
        {
            for (int i = 0; i < count; i++)
            {
                int randomRow = random.Next(0, Rows);
                int randomCol = random.Next(0, Columns);

                while (grid[randomRow, randomCol] != '#')
                {
                    randomRow = random.Next(0, Rows);
                    randomCol = random.Next(0, Columns);
                }

                grid[randomRow, randomCol] = symbol;
            }
        }
        public void UpdatePlayerPosition(int oldRow,int oldColumn,int newRow,int newColumn)
        {
            visibleGrid[oldRow, oldColumn] = '#';
            visibleGrid[newRow, newColumn] = '@';

        }

        public void Display()
        {
            for (int row = 0; row < Rows; row++)
            {
                Console.SetCursorPosition(40, 5 + row);

                for (int col = 0; col < Columns; col++)
                {
                    Console.Write(visibleGrid[row, col] + " ");
                }

                Console.WriteLine();
            }
        }
    }
}
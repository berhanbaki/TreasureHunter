using System;
using System.Collections.Generic;
using System.Text;
using TreasureHunter.Models;

namespace TreasureHunter.Game
{
    public class Map
    {
        private const int Rows = 20;
        private const int Columns = 20;

        private char[,] grid;
        private char[,] visibleGrid;
        private bool[,] dugGrid;
        private List<Mine> mines;
        private Random random = new Random();

        public Map()
        {
            grid = new char[Rows, Columns];
            visibleGrid = new char[Rows, Columns];
            dugGrid = new bool[Rows, Columns];
            mines = new List<Mine>();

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
                if (symbol == 'X')
                {
                    Mine mine = new Mine(5, randomRow, randomCol);
                    mines.Add(mine);
                }
            }
        }
        public void UpdatePlayerPosition(int oldRow,int oldColumn,int newRow,int newColumn)
        {
            if (dugGrid[oldRow, oldColumn])
            {
                visibleGrid[oldRow, oldColumn] = grid[oldRow,oldColumn];
            }
            else
            {
                visibleGrid[oldRow, oldColumn] = '#';
            }
            visibleGrid[newRow, newColumn] = '@';

        }
        public char Dig(int row, int column)
        {
            if (dugGrid[row, column] == true)
            {
                return ' ';
            }
            char symbol = grid[row, column];
            dugGrid[row, column] = true;

            return symbol;
        }
        public Mine GetMineAt(int row,int column)
        {
            foreach(Mine mine in mines)
            {
                if(mine.Row==row && mine.Column == column)
                {
                    return mine;

                }
            }
            return null;
        }
        public int GetExplodedMineCount()
        {
            int count=0;
            foreach (Mine mine in mines) 
            {
                if (mine.IsExploded == true)
                {
                    count += 1;

                }
            }
            return count;
        }
        public int GetRemainingMineCount()
        {
            int remaining = 30 - GetExplodedMineCount();
            return remaining;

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
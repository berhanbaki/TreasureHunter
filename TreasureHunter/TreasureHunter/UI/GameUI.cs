using System;
using System.Collections.Generic;
using System.Text;
using TreasureHunter.Models;

namespace TreasureHunter.UI
{
    public class GameUI
    {
        public void DisplayLeftPanel()
        {
            Console.SetCursorPosition(5, 3);
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("==========================");
            Console.SetCursorPosition(5, 5);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("TREASURE HUNTER");
            Console.SetCursorPosition(5, 7);
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("ESU'S TRAPPED MINE");
            Console.SetCursorPosition(5, 9);
            Console.WriteLine("==========================");
            Console.SetCursorPosition(5, 11);
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("DEVELOPED BY");
            Console.SetCursorPosition(5, 12);
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("BERHAN BAKİ");
            Console.ResetColor();
            
        }
        public void DisplayStats(Player player)
        {
            Console.SetCursorPosition(85, 5);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("PLAYER STATUS");
            Console.SetCursorPosition(85, 7);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"HEALTH: {player.Health} / 100 HP");
            int filledBars = player.Health / 5;
            Console.SetCursorPosition(85, 8);

            for (int i = 0; i < 20; i++)
            {
                if (i < filledBars)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("█");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write("█");
                }
            }

            

            Console.ResetColor();

        }
    }   
}

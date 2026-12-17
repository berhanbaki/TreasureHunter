
using System;
using TreasureHunter.Game;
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

        public void DisplayStats(Player player, Map map)
        {
            Console.SetCursorPosition(85, 5);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("PLAYER STATUS");

            Console.SetCursorPosition(85, 7);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"HEALTH: {player.Health} / 100 HP    ");

            int filledBars = player.Health / 5;
            string playerStatus = "HEALTHY";

            if (player.Health >= 70)
            {
                playerStatus = "HEALTHY";
            }
            else if (player.Health >= 40)
            {
                playerStatus = "INJURED";
            }
            else if (player.Health >= 1)
            {
                playerStatus = "CRITICAL";
            }
            else
            {
                playerStatus = "DEAD";
            }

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

            Console.SetCursorPosition(85, 10);

            if (playerStatus == "HEALTHY")
            {
                Console.ForegroundColor = ConsoleColor.Green;
            }
            else if (playerStatus == "INJURED")
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
            }
            else if (playerStatus == "CRITICAL")
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
            }

            Console.WriteLine($"STATUS: {playerStatus}         ");

            Console.SetCursorPosition(85, 12);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"SCORE: {player.Score}");

            Console.SetCursorPosition(85, 14);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"TREASURES FOUND: {player.TreasureFound}");

            Console.SetCursorPosition(85, 16);
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine($"REMAINING MINES: {map.GetRemainingMineCount()}");

            Console.SetCursorPosition(85, 18);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"MINES EXPLODED: {map.GetExplodedMineCount()}");

            Console.ResetColor();
        }

        public void DisplayEndScreen(Player player, Map map, bool hasWon)
        {
            Console.Clear();

            Console.SetCursorPosition(40, 3);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("TREASURE HUNTER");

            if (hasWon == true)
            {
                Console.SetCursorPosition(40, 6);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("YOU WIN!");
            }
            else
            {
                Console.SetCursorPosition(40, 6);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("GAME OVER!");
            }

            Console.SetCursorPosition(40, 9);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"SCORE: {player.Score}");

            Console.SetCursorPosition(40, 11);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"TREASURES FOUND: {player.TreasureFound} / 30");

            Console.SetCursorPosition(40, 13);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"MINES EXPLODED: {map.GetExplodedMineCount()}");

            Console.SetCursorPosition(40, 15);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"REMAINING HEALTH: {player.Health} HP");

            Console.SetCursorPosition(40, 18);
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("PRESS ANY KEY TO CONTINUE");

            Console.ResetColor();
        }
    }
}

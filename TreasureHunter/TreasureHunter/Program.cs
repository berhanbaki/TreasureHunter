
using System;
using TreasureHunter.Game;
using TreasureHunter.Models;
using TreasureHunter.UI;

namespace TreasureHunter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GameUI gameui = new GameUI();
            Player player = new Player("Berhan");
            Map map = new Map();

            gameui.DisplayLeftPanel();
            gameui.DisplayStats(player, map);
            map.Display();

            ConsoleKeyInfo key;

            while (true)
            {
                key = Console.ReadKey(true);

                int newRow = player.Row;
                int newCol = player.Column;

                switch (key.Key)
                {
                    case ConsoleKey.W:
                        newRow = player.Row - 1;
                        break;

                    case ConsoleKey.S:
                        newRow = player.Row + 1;
                        break;

                    case ConsoleKey.A:
                        newCol = player.Column - 1;
                        break;

                    case ConsoleKey.D:
                        newCol = player.Column + 1;
                        break;

                    case ConsoleKey.Spacebar:

                        char dugSymbol = map.Dig(player.Row, player.Column);

                        if (dugSymbol == '$')
                        {
                            player.FindTreasure();
                            player.AddScore(100);
                        }
                        else if (dugSymbol == 'X')
                        {
                            Mine mine = map.GetMineAt(player.Row, player.Column);

                            if (mine != null)
                            {
                                mine.Explode();
                                player.TakeDamage(mine.Damage);

                                if (player.Health <= 0)
                                {
                                    gameui.DisplayEndScreen(player, map, false);
                                    Console.ReadKey();
                                    return;
                                }
                            }
                        }

                        gameui.DisplayStats(player, map);

                        if (player.TreasureFound == 30)
                        {
                            gameui.DisplayEndScreen(player, map, true);
                            Console.ReadKey();
                            return;
                        }

                        continue;

                    default:
                        continue;
                }

                if (newRow < 0 || newRow > 19 ||
                    newCol < 0 || newCol > 19)
                {
                    continue;
                }

                int oldRow = player.Row;
                int oldCol = player.Column;

                player.Move(newRow, newCol);

                map.UpdatePlayerPosition(oldRow, oldCol, newRow, newCol);

                map.Display();
            }
        }
    }
}

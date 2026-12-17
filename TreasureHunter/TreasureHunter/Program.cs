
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
            MainMenu menu = new MainMenu();
            menu.DisplayMenu();

            int selectedOption = menu.HandleMenuInput();

            SaveManager saveManager = new SaveManager();
            GameUI gameui = new GameUI();

            Player player;
            Map map;

            switch (selectedOption)
            {
                case 0:
                    player = new Player("Berhan");
                    map = new Map();
                    break;

                case 1:
                    {
                        SaveData? saveData = saveManager.LoadGame();

                        if (saveData == null)
                        {
                            Console.WriteLine("No saved game found!");
                            Console.WriteLine("Press any key to exit...");
                            Console.ReadKey();
                            return;
                        }

                        player = new Player(
                            saveData.Name,
                            saveData.Health,
                            saveData.Score,
                            saveData.TreasureFound,
                            saveData.Row,
                            saveData.Column);

                        map = new Map(saveData);
                        break;
                    }

                case 4:
                    return;

                default:
                    return;
            }

            Console.Clear();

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
                    case ConsoleKey.F5:
                        SaveData saveData = map.CreateSaveData(player);
                        saveManager.SaveGame(saveData);

                        Console.SetCursorPosition(85, 15);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("GAME SAVED!");
                        Console.ResetColor();

                        continue;

                    case ConsoleKey.Spacebar:

                        char dugSymbol = map.Dig(player.Row, player.Column);

                        if (dugSymbol == '$')
                        {
                            player.FindTreasure();
                            player.AddScore(100);
                        }
                        else if (dugSymbol == 'X')
                        {
                            Mine mine = map.GetMineAt(
                                player.Row,
                                player.Column);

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

                map.UpdatePlayerPosition(
                    oldRow,
                    oldCol,
                    newRow,
                    newCol);

                map.Display();
            }
        }
    }
}

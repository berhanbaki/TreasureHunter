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
            gameui.DisplayStats(player);
            map.Display();

            ConsoleKeyInfo key;
            while (true)
            {
                key = Console.ReadKey(true);
                int newRow, newCol;
                switch (key.Key)
                {
                    case ConsoleKey.W:
                        newRow = player.Row - 1;
                        newCol = player.Column;
                        break;
                    case ConsoleKey.S:
                        newRow = player.Row + 1;
                        newCol = player.Column;
                        break;
                    case ConsoleKey.A:
                        newRow = player.Row;
                        newCol = player.Column - 1;
                        break;
                    case ConsoleKey.D:
                        newRow = player.Row;
                        newCol = player.Column + 1;
                        break;
                    default:
                        continue;
                }
                if (newRow < 0 || newRow > 19 || newCol < 0 || newCol > 19)
                {

                }
                else
                {
                    int oldRow = player.Row;
                    int oldCol = player.Column;
                    player.Move(newRow, newCol);
                    map.UpdatePlayerPosition(oldRow, oldCol, newRow, newCol);
                    map.Display();
                }
            }
            
            Console.ReadKey();
        }
    }
}
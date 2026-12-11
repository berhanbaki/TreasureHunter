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

            Console.ReadKey();
        }
    }
}
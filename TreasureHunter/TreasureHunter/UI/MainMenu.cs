using System;

namespace TreasureHunter.UI
{
    public class MainMenu
    {
        private int selectedOption=0;
        public void DisplayMenu()
        {
            Console.Clear();
            Console.CursorVisible = false;
            Console.SetCursorPosition(40, 3);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("TREASURE HUNTER");

            Console.SetCursorPosition(40, 5);
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("ESU'S TRAPPED MINE");
            Console.SetCursorPosition(35, 7);
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("================================");
            string[] menuOptions= {"NEW GAME","LOAD GAME","HOW TO PLAY","HIGH SCORES","EXIT"};
            for(int i = 0; i < menuOptions.Length; i++)
            {
                Console.SetCursorPosition(40, 10 + (i * 2));
                if (selectedOption == i)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("> " + menuOptions[i]);
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Gray;
                    Console.WriteLine("  " + menuOptions[i]);
                }
            }
            
        }
        public int HandleMenuInput()
        {
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                switch (key.Key)
                {
                    case ConsoleKey.W:
                        selectedOption -= 1;
                        break;
                    case ConsoleKey.UpArrow:
                        selectedOption -= 1;
                        break;
                    case ConsoleKey.S:
                        selectedOption += 1;
                        break;
                    case ConsoleKey.DownArrow:
                        selectedOption += 1;
                        break;
                    case ConsoleKey.Enter:

                        return selectedOption;
                }
                if (selectedOption < 0)
                {
                    selectedOption = 4;
                }
                else if (selectedOption > 4)
                {

                    selectedOption = 0;
                }
                DisplayMenu();
            }
            
            

        }

    }
}
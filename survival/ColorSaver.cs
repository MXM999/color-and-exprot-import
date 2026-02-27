using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace survival
{
    
    internal class ColorSaver
    {
        ConsoleColor bColor = ConsoleColor.Magenta;
        ConsoleColor fColor = ConsoleColor.Cyan;

        public void ChoiesColor()
        {
            selectColor("foreg");
            selectColor("back");
        }
        private void selectColor(string side)
        {
            if (side == "back")
            {
                Console.WriteLine(side + "color : ");
                Console.WriteLine("1 - red 2- blue 3- green");
                switch (Console.ReadLine())
                {
                    case "1":
                        bColor = ConsoleColor.Red;
                        break;
                    case "2":
                        bColor = ConsoleColor.Blue;
                        break;
                    case "3":
                        bColor = ConsoleColor.Green;
                        break;
                }
            }
            else if(side == "foreg")
            {
                Console.WriteLine(side + "color : ");
                Console.WriteLine("1 - red 2- blue 3- green");
                switch (Console.ReadLine())
                {
                    case "1":
                        fColor = ConsoleColor.Red;
                        break;
                    case "2":
                        fColor = ConsoleColor.Blue;
                        break;
                    case "3":
                        fColor = ConsoleColor.Green;
                        break;
                }
            }
        }

        public void setColor()
        {
            Console.ForegroundColor = fColor;
            Console.BackgroundColor = bColor;
        }
    }
}

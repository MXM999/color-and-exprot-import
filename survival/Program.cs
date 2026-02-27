using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace survival
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("1 - change color");
                Console.WriteLine("2 - export color");
                Console.WriteLine("3 - import color");
                Console.WriteLine("4 - GetColor ");

                string ask = Console.ReadLine();

                switch (Enum.Parse(typeof(choies), ask))
                {
                    case choies.change:
                        ColorSaver co1 = new ColorSaver();
                        co1.ChoiesColor();
                        co1.setColor();
                        break;

                    case choies.export:
                        saveInFile.export();
                        break;

                    case choies.import:
                        ReadFile.readData();
                        break;

                    case choies.GetColor:
                        getColorAndPrint();
                        break;
                }
            }
        }

        public static void getColorAndPrint()
        {
            ConsoleColor F = Console.ForegroundColor;
            ConsoleColor B = Console.BackgroundColor;
            Console.WriteLine("the foregr color is : " + F);
            Console.WriteLine("the Back color is : " + B);
        }
       
    }
    public enum choies
    {
       none, change, export, import, GetColor
    }
}

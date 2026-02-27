using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace survival
{
    internal class ReadFile
    {
        public static void readData()
        {
            StreamReader gg = new StreamReader("Color data.txt");
                string[] data_read =  File.ReadAllLines("Color data.txt");

            for (int i = 0; i < data_read.Length; i++)
            {
                string[] new_data = data_read[i].Split(' ');
                if (new_data[1] == "foregound")
                {
                    Console.ForegroundColor = (ConsoleColor)Enum.Parse(typeof(ConsoleColor), new_data[5]);
                }
                else if (new_data[1] == "background")
                {
                    Console.BackgroundColor = (ConsoleColor)Enum.Parse(typeof(ConsoleColor), new_data[5]);
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace survival
{
    internal class saveInFile
    {
        public static void export()
        {
            StreamWriter bb = new StreamWriter("Color data.txt");
            bb.WriteLine("the foregound color is : " + Console.ForegroundColor);
            bb.WriteLine("the background color is : " + Console.BackgroundColor);
            bb.Close();
        }
    }
}

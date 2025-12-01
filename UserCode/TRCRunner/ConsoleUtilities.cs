using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TRCRunner
{
    class ConsoleUtilities
    {
        public static void LogError(string text, string currentFile, int currentLine)
        {
            Console.WriteLine(@"{0}({1},0): error: {2}", currentFile, currentLine, text);
        }
    }
}

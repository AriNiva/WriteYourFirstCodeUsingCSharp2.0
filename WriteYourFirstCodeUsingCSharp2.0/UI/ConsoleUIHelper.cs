
namespace WriteYourFirstCodeUsingCSharp2._0.UI
{
    internal static class ConsoleUIHelper
    {
        public static void PrintHeader(string header) 
        { 
            Console.WriteLine(header);
            Console.WriteLine();
        }

        public static void PrintLines(IEnumerable<string> lines) 
        {
            foreach (string line in lines) 
            {
                Console.WriteLine(line);
            }

            Console.WriteLine();
        }

        public static void PrintText(string text) 
        {
            Console.WriteLine(text);
            Console.WriteLine();
        }

        public static void PrintInt(int value)
        {
            Console.WriteLine(value);
            Console.WriteLine();
        }
    }
}



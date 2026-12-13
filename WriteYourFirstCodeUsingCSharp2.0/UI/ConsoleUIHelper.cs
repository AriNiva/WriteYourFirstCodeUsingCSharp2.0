
namespace WriteYourFirstCodeUsingCSharp2._0.UI
{
    internal static class ConsoleUIHelper
    {
        public static void PrintHeader(string header) 
        { 
            Console.WriteLine(header);
            Console.WriteLine();
        }

        public static void PrintStringLines(IEnumerable<string> lines) 
        {
            foreach (string line in lines) 
            {
                Console.WriteLine(line);
            }

            Console.WriteLine();
        }

        public static void PrintDecimalLines(IEnumerable<decimal> lines) 
        {  
            foreach (decimal line in lines)
            {  
                Console.WriteLine(line); 
            }

            Console.WriteLine();
        }

        public static void PrintIntLines(IEnumerable<int> lines) 
        {  
            foreach (int line in lines) 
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

        public static void PrintDecimal(decimal value) 
        {
            Console.WriteLine(value);
            Console.WriteLine();
        }
    }
}





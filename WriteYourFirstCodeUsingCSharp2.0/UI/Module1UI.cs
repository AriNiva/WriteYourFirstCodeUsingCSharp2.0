using WriteYourFirstCodeUsingCSharp2._0.Interfaces;

namespace WriteYourFirstCodeUsingCSharp2._0.UI
{
    internal class Module1UI(IModule1Logic logic)
    {
        public void Execute() 
        {
            string moduleHeader = logic.GetModuleHeader();
            string example1 = logic.GetExample1Header();
            
            Console.WriteLine("========================================");
            Console.WriteLine(moduleHeader);
            Console.WriteLine("========================================");
            Console.WriteLine();

            Console.WriteLine(example1);
            Console.WriteLine();
            foreach (string line in logic.GetExample1()) 
            {
                Console.WriteLine(line);
            }
            Console.WriteLine();
        }
    }
}

            

using WriteYourFirstCodeUsingCSharp2._0.Interfaces;

namespace WriteYourFirstCodeUsingCSharp2._0.UI
{
    internal class Module1UI(IModule1Logic logic)
    {
        public void Execute() 
        {
            string module1Header = logic.GetModule1Header();
            string example1Header = logic.GetExample1Header();
            string example2Header = logic.GetExample2Header();
            string example3Header = logic.GetExample3Header();
            string challengeHeader = logic.GetChallengeHeader();
            string example2 = logic.GetExample2();
            
            Console.WriteLine("========================================");
            Console.WriteLine(module1Header);
            Console.WriteLine("========================================");
            Console.WriteLine();
            
            Console.WriteLine(example1Header);
            Console.WriteLine();
            foreach (string example1Line in logic.GetExample1()) 
            {
                Console.WriteLine(example1Line);
            }
            Console.WriteLine();

            Console.WriteLine(example2Header);
            Console.WriteLine();
            Console.WriteLine(example2);
            Console.WriteLine();

            Console.WriteLine(example3Header);
            Console.WriteLine();  
            foreach (string example3Line in logic.GetExample3()) 
            {
                Console.WriteLine(example3Line);  
            }
            Console.WriteLine();

            Console.WriteLine(challengeHeader);
            Console.WriteLine();
            foreach (string challengeLine in logic.GetChallenge())
            {
                Console.WriteLine(challengeLine);
            }
            Console.WriteLine();
        }
    }
}


            

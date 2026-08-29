using System.Collections.Generic;
using WriteYourFirstCodeUsingCSharp2._0.Interfaces;

namespace WriteYourFirstCodeUsingCSharp2._0.Services
{
    internal class Module1LogicService : IModule1Logic
    {
        public string GetModuleHeader() 
        {
            string moduleHeader = "Module 1: Write your first C# code.";
            return moduleHeader;
        }

        public string GetExample1Header() 
        {
            string example1Header = "-- RunYourFirstCode --";
            return example1Header;
        }

        public List<string> GetExample1() 
        {
            List<string> exampleStrings = new List<string>();

            exampleStrings.Add("Run your first code");
            exampleStrings.Add("Hello, World!");

            return exampleStrings;
        }
    }
}


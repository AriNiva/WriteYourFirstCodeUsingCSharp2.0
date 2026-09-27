using System.Collections.Generic;
using WriteYourFirstCodeUsingCSharp2._0.Interfaces;

namespace WriteYourFirstCodeUsingCSharp2._0.Services
{
    internal class Module1LogicService : IModule1Logic
    {
        public string GetModule1Header() 
        {
            string module1Header = "Module 1: Write your first C# code.";
            return module1Header;
        }

        public string GetExample1Header() 
        {
            string example1Header = "-- Example 1 --";
            return example1Header;
        }

        public List<string> GetExample1() 
        {
            List<string> example1Strings = ["Run your first code", "Hello, World!"];

            return example1Strings;
        }

        public string GetExample2Header() 
        {
            string example2Header = "-- Example 2 --";
            return example2Header;
        }

        public string GetExample2() 
        {
            string example2String = "Congratulations! You wrote your first lines of code.";
            return example2String;
        }

        public string GetExample3Header() 
        {
            string example3Header = "-- Example 3 --";
            return example3Header;
        }

        public List<string> GetExample3() 
        { 
            List<string> example3Strings = ["Congratulations!", "You wrote your first lines of code."];

            return example3Strings;
        }

        public string GetChallengeHeader() 
        {
            string challengeHeader = "-- Challenge --";
            return challengeHeader;
        }

        public List<string> GetChallenge() 
        { 
            List<string> challengeStrings = ["This is the first line", "This is the second line"];

            return challengeStrings;
        }

    }
}


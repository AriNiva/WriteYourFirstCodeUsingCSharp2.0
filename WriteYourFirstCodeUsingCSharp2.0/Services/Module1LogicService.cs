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
            string example1Header = "-- Example 1 --";
            return example1Header;
        }

        public List<string> GetExample1() 
        {
            List<string> example1Strings = new List<string>();

            example1Strings.Add("Run your first code");
            example1Strings.Add("Hello, World!");

            return example1Strings;
        }

        public string GetExample2Header() 
        {
            string example2Header = "-- Example 2 --";
            return example2Header;
        }

        public string GetExample2() 
        {
            string example2String = $"Congratulations! You wrote your first lines of code.";
            return example2String;
        }

        public string GetExample3Header() 
        {
            string example3Header = "-- Example 3 --";
            return example3Header;
        }

        public List<string> GetExample3() 
        { 
            List<string> example3Strings = new List<string>();

            example3Strings.Add("Congratulations!");
            example3Strings.Add("You wrote your first lines of code.");

            return example3Strings;
        }

        public string GetChallengeHeader() 
        {
            string challengeHeader = "-- Challenge --";
            return challengeHeader;
        }

        public List<string> GetChallenge() 
        { 
            List<string> challengeStrings = new List<string>();

            challengeStrings.Add("This is the first line");
            challengeStrings.Add("This is the second line");

            return challengeStrings;
        }

    }
}


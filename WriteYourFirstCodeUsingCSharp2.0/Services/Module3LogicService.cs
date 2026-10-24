using WriteYourFirstCodeUsingCSharp2._0.Interfaces;

namespace WriteYourFirstCodeUsingCSharp2._0.Services
{
    internal class Module3LogicService : IModule3Logic
    {
        public string GetModule3Header() 
        {
            string module3Header = "Module 3: Perform basic string formatting in C#.";
            return module3Header;
        }

        public string GetCharacterEscapeSequencesHeader() 
        {
            string characterEscapeSequencesHeader = "-- Character escape sequences --";
            return characterEscapeSequencesHeader;
        }

        public List<string> GetCharacterEscapeSequences() 
        {
            List<string> combinedStrings =
                ["Hello\nWorld!",
                 "Hello\tWorld!",
                 "Hello \"World\"",
                 "c:\\source\\repos"];

            return combinedStrings;
        }
    }
}

        

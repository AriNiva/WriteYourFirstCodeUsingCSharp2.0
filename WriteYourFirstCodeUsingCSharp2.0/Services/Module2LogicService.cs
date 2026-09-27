
namespace WriteYourFirstCodeUsingCSharp2._0.Services
{
    internal class Module2LogicService
    {
        internal string GetModule2Header() 
        {
            string module2Header = "Module 2: Store and retrieve data using literal and variable values in C#";
            return module2Header;
        }

        internal string GetFloatLiteralHeader() 
        {
            string floatLiteralHeader = "-- Print float literals --";
            return floatLiteralHeader;
        }

        internal float GetFloatLiteral() 
        {
            float exampleFloat = 0.25F;
            return exampleFloat;
        }

        internal string GetDoubleLiteralHeader() 
        {
            string doubleLiteralHeader = "-- Print double literals --";
            return doubleLiteralHeader;
        }

        internal double GetDoubleLiteral() 
        {
            double exampleDouble = 2.625;
            return exampleDouble;
        }

        internal string GetDecimalLiteralHeader() 
        {
            string decimalLiteralHeader = "--Print decimal literals --";
            return decimalLiteralHeader;
        }

        internal decimal GetDecimalLiteral() 
        {
            decimal exampleDecimal = 12.39816m;
            return exampleDecimal;
        }

        internal string GetBoolLiteralsHeader() 
        {
            string boolLiteralHeader = "-- Print bool literals --";
            return boolLiteralHeader;
        }

        internal List<bool> GetBoolLiterals() 
        {
            List <bool> exampleBools = [true, false]; 

            return exampleBools;
        }

        internal string GetVariableExamplesHeader() 
        {
            string variableExampleHeader = "-- Print variable examples --";
            return variableExampleHeader;
        }

        internal List<string> GetVariableExamples() 
        {
            // Merkkijonoksi muuntaminen ei riko mitään - se on esitysvaihe
            /* Ajattele näin:
               Logiikka: "Minulla on oikeat tietotyypit, teen niillä oikeat asiat."
               UI: "Minä esittelen nämä käyttäjälle."*/

            string firstName = "Ari";
            char userOption = 'y';
            int gameScore = 5;
            decimal particlesPerMillion = 1.25m;
            bool processedCustomer = true;

            List<string> variableExamples = 
                [firstName,
                 userOption.ToString(),
                 gameScore.ToString(),
                 particlesPerMillion.ToString(),
                 processedCustomer.ToString()];

            return variableExamples;
        }
    }
}

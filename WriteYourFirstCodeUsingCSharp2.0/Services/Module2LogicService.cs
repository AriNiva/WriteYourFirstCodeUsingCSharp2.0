
using WriteYourFirstCodeUsingCSharp2._0.Interfaces;

namespace WriteYourFirstCodeUsingCSharp2._0.Services
{
    internal class Module2LogicService : IModule2Logic
    {
        public string GetModule2Header() 
        {
            string module2Header = "Module 2: Store and retrieve data using literal and variable values in C#";
            return module2Header;
        }

        public string GetFloatLiteralHeader() 
        {
            string floatLiteralHeader = "-- Print float literals --";
            return floatLiteralHeader;
        }

        public float GetFloatLiteral() 
        {
            float exampleFloat = 0.25F;
            return exampleFloat;
        }

        public string GetDoubleLiteralHeader() 
        {
            string doubleLiteralHeader = "-- Print double literals --";
            return doubleLiteralHeader;
        }

        public double GetDoubleLiteral() 
        {
            double exampleDouble = 2.625;
            return exampleDouble;
        }

        public string GetDecimalLiteralHeader() 
        {
            string decimalLiteralHeader = "--Print decimal literals --";
            return decimalLiteralHeader;
        }

        public decimal GetDecimalLiteral() 
        {
            decimal exampleDecimal = 12.39816m;
            return exampleDecimal;
        }

        public string GetBoolLiteralsHeader() 
        {
            string boolLiteralHeader = "-- Print bool literals --";
            return boolLiteralHeader;
        }

        public List<string> GetBoolLiterals() 
        {
            bool exampleTrue = true;
            bool exampleFalse = false;

            List <string> exampleBools = [exampleTrue.ToString(), exampleFalse.ToString()]; 

            return exampleBools;
        }

        public string GetVariableExamplesHeader() 
        {
            string variableExampleHeader = "-- Print variable examples --";
            return variableExampleHeader;
        }

        public List<string> GetVariableExamples() 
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

        public string GetDeclareAndAssignVariableValueHeader() 
        {
            string declareAndAssignVariableValueHeader = "-- Declare and assign variable value --";
            return declareAndAssignVariableValueHeader;
        }

        public string GetDeclareAndAssignVariableValue() 
        {
            string firstName;
            firstName = "Bob";
            return firstName;
        }

        public string GetReUseAndReAssignVariableHeader() 
        {
            string reuseAndreassignVariableHeader = "-- Reuse and reassign variable --";
            return reuseAndreassignVariableHeader;
        }

        public List<string> GetReUseAndReAssignVariable() 
        {
            string firstName;

            firstName = "Bob";
            string first = firstName;

            firstName = "Liem";
            string second = firstName;

            firstName = "Isabella";
            string third = firstName;

            firstName = "Yasmin";
            string fourth = firstName;

            List<string> reuseAndreassignVariable =
                [first,
                 second,
                 third,
                 fourth];

            return reuseAndreassignVariable;
        }

        public string GetInitializeVariableHeader() 
        {
            string initializeVariableHeader = "-- Initialize variable --";
            return initializeVariableHeader;
        }

        public string GetInitializeVariable() 
        {
            string firstName = "Bob";
            return firstName;
        }

        public string GetImplicitlyTypedVariablesHeader() 
        {
            string implicitlyTypedVariableHeader = "-- Print implicitly typed variables --";
            return implicitlyTypedVariableHeader;
        }

        public List<string> GetImplicitlyTypedVariables() 
        {
            var message = "Hello World!";
            var number = 1;

            List<string> implicitlyTypedVariables = [message, number.ToString()];

            return implicitlyTypedVariables;
        }

        public string GetChallenge2Header() 
        {
            string challenge2Header = "-- Challenge 2 --";
            return challenge2Header;
        }

        public string GetChallenge2() 
        {
            string firstName = "Bob";
            int messages = 3;
            decimal temperature = 34.4m;

            string challengeString = $"Hello {firstName}. You have {messages} messages in your inbox. The temperature is {temperature} celsius.";

            return challengeString;
        }
    }
}

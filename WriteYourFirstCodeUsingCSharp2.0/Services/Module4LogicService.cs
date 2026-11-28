using WriteYourFirstCodeUsingCSharp2._0.Interfaces;

namespace WriteYourFirstCodeUsingCSharp2._0.Services
{
    internal class Module4LogicService : IModule4Logic
    {
        public string GetModule4Header() 
        {
            string module4Header = "Module 4: Perform basic operations on numbers in C#";
            return module4Header;
        }

        public string GetAddTwoNumericValuesHeader() 
        {
            string addTwoNumericValuesHeader = "-- Add two numeric values --";
            return addTwoNumericValuesHeader;
        }

        public int GetAddTwoNumericValues() 
        {
            int firstNumber = 12;
            int secondNumber = 7;

            return firstNumber + secondNumber;
        }

        public string GetMixDataTypesToForceImplicitTypeConversionsHeader() 
        {
            string getMixDataTypesToForceImplicitTypeConversionsHeader = "-- Mix data types to force implicit type conversions --";
            return getMixDataTypesToForceImplicitTypeConversionsHeader;
        }

        public string GetMixDataTypesToForceImplicitTypeConversions() 
        {
            string firstName = "Bob";
            int widgetsSold = 7;

            return $"{firstName} sold {widgetsSold} widgets.";
        }

        public string GetPerformBasicMathOperationsHeader() 
        {
            string getPerformBasicMathOperationsHeader = "-- Perform basic math operations --";
            return getPerformBasicMathOperationsHeader;
        }

        public List<string> GetPerformBasicMathOperations() 
        {
            int sum = 7 + 5;
            int difference = 7 - 5;
            int product = 7 * 5;
            int quotient = 7 / 5;

            List<string> results =
                [$"Sum: {sum}",
                 $"Difference: {difference}",
                 $"Product: {product}",
                 $"Quotient: {quotient}"];

            return results;
        }
    }
}

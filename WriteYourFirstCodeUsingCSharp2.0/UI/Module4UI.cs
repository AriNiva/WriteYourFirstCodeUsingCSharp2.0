using WriteYourFirstCodeUsingCSharp2._0.Interfaces;

namespace WriteYourFirstCodeUsingCSharp2._0.UI
{
    internal class Module4UI(IModule4Logic logic)
    {
        /* Vastuiden erottaminen
          
           Ilman apuluokkaa muut ModuleUI:t
           
            - hakevat datan
            ─ tulostavat datan

           Apuluokan kanssa:

           Module4UI
            └── ohjaa toimintaa

           ConsoleUIHelper
            └── vastaa tulostamisesta*/

        public void Execute() 
        {
            Console.WriteLine("========================================");
            Console.WriteLine(logic.GetModule4Header());
            Console.WriteLine("========================================");
            Console.WriteLine();

            ConsoleUIHelper.PrintHeader(logic.GetAddTwoNumericValuesHeader());
            ConsoleUIHelper.PrintInt(logic.GetAddTwoNumericValues());
            ConsoleUIHelper.PrintHeader(logic.GetMixDataTypesToForceImplicitTypeConversionsHeader());
            ConsoleUIHelper.PrintText(logic.GetMixDataTypesToForceImplicitTypeConversions());
            ConsoleUIHelper.PrintHeader(logic.GetMoreAdvancedCaseOfAddingNumbersAndConcatenatingStringsHeader());
            ConsoleUIHelper.PrintText(logic.GetMoreAdvancedCaseOfAddingNumbersAndConcatenatingStrings());
            ConsoleUIHelper.PrintHeader(logic.GetAddParenthesesToClarifyYourIntentionToTheCompilerHeader());
            ConsoleUIHelper.PrintText(logic.GetAddParenthesesToClarifyYourIntentionToTheCompiler());
            ConsoleUIHelper.PrintHeader(logic.GetPerformBasicMathOperationsHeader());
            ConsoleUIHelper.PrintStringLines(logic.GetPerformBasicMathOperations());
            ConsoleUIHelper.PrintHeader(logic.GetPerformDivisionUsingLiteralDecimalDataHeader());
            ConsoleUIHelper.PrintDecimalLines(logic.GetPerformDivisionUsingLiteralDecimalData());
            ConsoleUIHelper.PrintHeader(logic.GetCastResultsOfIntegerDivisionHeader());
            ConsoleUIHelper.PrintDecimal(logic.GetCastResultsOfIntegerDivision());
            ConsoleUIHelper.PrintHeader(logic.GetDetermineRemainderAfterIntegerDivisionHeader());
            ConsoleUIHelper.PrintStringLines(logic.GetDetermineRemainderAfterIntegerDivision());
            ConsoleUIHelper.PrintHeader(logic.GetForLoopHeader());
            ConsoleUIHelper.PrintStringLines(logic.GetForLoop());
            ConsoleUIHelper.PrintHeader(logic.GetCSharpOrderOfOperationsHeader());
            ConsoleUIHelper.PrintIntLines(logic.GetCSharpOrderOfOperations());
            ConsoleUIHelper.PrintHeader(logic.GetIncrementValueHeader());
            ConsoleUIHelper.PrintIntLines(logic.GetIncrementValue());
            ConsoleUIHelper.PrintHeader(logic.GetIncrementAndDecrementValueHeader());
            ConsoleUIHelper.PrintStringLines(logic.GetIncrementAndDecrementValue());
            ConsoleUIHelper.PrintHeader(logic.GetIncrementOperatorBeforeAndAfterTheValueHeader());
            ConsoleUIHelper.PrintStringLines(logic.GetIncrementOperatorBeforeAndAfterTheValue());
            ConsoleUIHelper.PrintHeader(logic.GetConvertFahrenheitToCelsiusHeader());
            ConsoleUIHelper.PrintText(logic.GetConvertFahrenheitToCelsius());
        }
    }
}

            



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
            ConsoleUIHelper.PrintHeader(logic.GetPerformBasicMathOperationsHeader());
            ConsoleUIHelper.PrintLines(logic.GetPerformBasicMathOperations());
                
        }
    }
}

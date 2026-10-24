using WriteYourFirstCodeUsingCSharp2._0.Interfaces;

namespace WriteYourFirstCodeUsingCSharp2._0.UI
{
    internal class Module2UI(IModule2Logic logic)
    {
        public void Execute() 
        { 
            string module2Header = logic.GetModule2Header();
            string floatLiteralHeader = logic.GetFloatLiteralHeader();
            float exampleFloat = logic.GetFloatLiteral();
            string doubleLiteralHeader = logic.GetDoubleLiteralHeader();
            double exampleDouble = logic.GetDoubleLiteral();
            string decimalLiteralHeader = logic.GetDecimalLiteralHeader();
            decimal exampleDecimal = logic.GetDecimalLiteral();
            string boolLiteralHeader = logic.GetBoolLiteralsHeader();
            string variableExampleHeader = logic.GetVariableExamplesHeader();
            string declareAndAssignVariableValueHeader = logic.GetDeclareAndAssignVariableValueHeader();
            string declareAndAssignVariableValue = logic.GetDeclareAndAssignVariableValue();
            string reuseAndreassignVariableHeader = logic.GetReUseAndReAssignVariableHeader();
            string initializeVariableHeader = logic.GetInitializeVariableHeader();
            string initializeVariable = logic.GetInitializeVariable();
            string implicitlyTypedVariableHeader = logic.GetImplicitlyTypedVariablesHeader();
            string challenge2Header = logic.GetChallenge2Header();
            string challenge2 = logic.GetChallenge2();

            Console.WriteLine("========================================");
            Console.WriteLine(module2Header);
            Console.WriteLine("========================================");
            Console.WriteLine();

            Console.WriteLine(floatLiteralHeader);
            Console.WriteLine();
            Console.WriteLine(exampleFloat);
            Console.WriteLine();

            Console.WriteLine(doubleLiteralHeader);
            Console.WriteLine();
            Console.WriteLine(exampleDouble);
            Console.WriteLine();

            Console.WriteLine(decimalLiteralHeader);
            Console.WriteLine();
            Console.WriteLine(exampleDecimal);
            Console.WriteLine();

            Console.WriteLine(boolLiteralHeader);
            Console.WriteLine();
            foreach (string exampleBools in logic.GetBoolLiterals()) 
            { 
                Console.WriteLine(exampleBools);
            }
            Console.WriteLine();

            Console.WriteLine(variableExampleHeader);
            Console.WriteLine();
            foreach (string variableExamples in logic.GetVariableExamples()) 
            { 
                Console.WriteLine(variableExamples); 
            }
            Console.WriteLine();

            Console.WriteLine(declareAndAssignVariableValueHeader);
            Console.WriteLine();
            Console.WriteLine(declareAndAssignVariableValue);
            Console.WriteLine();

            Console.WriteLine(reuseAndreassignVariableHeader);
            Console.WriteLine();
            foreach (string variable in logic.GetReUseAndReAssignVariable()) 
            { 
                Console.WriteLine(variable);
            }
            Console.WriteLine();

            Console.WriteLine(initializeVariableHeader);
            Console.WriteLine();
            Console.WriteLine(initializeVariable);
            Console.WriteLine();

            Console.WriteLine(implicitlyTypedVariableHeader);
            Console.WriteLine();
            foreach (string implicitlyTypedVariable in logic.GetImplicitlyTypedVariables()) 
            { 
                Console.WriteLine(implicitlyTypedVariable);
            } 
            Console.WriteLine();

            Console.WriteLine(challenge2Header);
            Console.WriteLine();
            Console.WriteLine(challenge2);
            Console.WriteLine();
        }
    }
}

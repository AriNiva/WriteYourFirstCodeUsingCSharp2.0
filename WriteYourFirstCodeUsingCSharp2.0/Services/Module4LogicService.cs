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
            string mixDataTypesToForceImplicitTypeConversionsHeader = "-- Mix data types to force implicit type conversions --";
            return mixDataTypesToForceImplicitTypeConversionsHeader;
        }

        public string GetMixDataTypesToForceImplicitTypeConversions() 
        {
            string firstName = "Bob";
            int widgetsSold = 7;

            return firstName + " sold " + widgetsSold + " widgets.";
        }

        public string GetMoreAdvancedCaseOfAddingNumbersAndConcatenatingStringsHeader() 
        {
            string moreAdvancedCaseOfAddingNumbersAndConcatenatingStringsHeader = "-- More advanced case of adding numbers and concatenating strings --";
            return moreAdvancedCaseOfAddingNumbersAndConcatenatingStringsHeader;
        }

        public string GetMoreAdvancedCaseOfAddingNumbersAndConcatenatingStrings() 
        {
            string firstName = "Bob";
            int widgetsSold = 7;

            return firstName + " sold " + widgetsSold + 7 + " widgets.";
        }

        public string GetAddParenthesesToClarifyYourIntentionToTheCompilerHeader() 
        {
            string addParenthesesToClarifyYourIntentionToTheCompilerHeader = "-- Add parentheses to clarify your intention to the compiler --";
            return addParenthesesToClarifyYourIntentionToTheCompilerHeader;
        }

        public string GetAddParenthesesToClarifyYourIntentionToTheCompiler() 
        {
            /*The parentheses symbol() becomes another overloaded operator. 
                In this case, the opening and closing parentheses form the order of operations operator, 
                just like you might use in a mathematical formula.
                You indicate that you want the inner - most parentheses resolved first resulting in the addition of int values widgetsSold and the value 7.
                Once that is resolved, then it will implicitly convert the result to a string so that it can be concatenated with the rest of the message.

                Note

                You should probably avoid performing both a calculation and concatenation in a single line of code.
                The point here is to help you understand how to view operators and operands the way the compiler does.*/

            string firstName = "Bob";
            int widgetsSold = 7;

            return firstName + " sold " + (widgetsSold + 7) + " widgets.";
        }

        public string GetPerformBasicMathOperationsHeader() 
        {
            string PerformBasicMathOperationsHeader = "-- Perform basic math operations --";
            return PerformBasicMathOperationsHeader;
        }

        public List<string> GetPerformBasicMathOperations() 
        {
            /*As you can see:

            + is the addition operator
            - is the subtraction operator
            * is the multiplication operator
            / is the division operator*/

            /*However, the resulting quotient of the division example may not be what you may have expected.
            The values after the decimal are truncated from the quotient since it is defined as an int, 
            and int cannot contain values after the decimal.*/

            //Ohjelmoinnissa “truncation” tarkoittaa aina sitä, että desimaalit pudotetaan pois ilman pyöristystä.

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

        public string GetPerformDivisionUsingLiteralDecimalDataHeader() 
        {
            string performDivisionUsingLiteralDecimalDataHeader = "-- Perform division using literal decimal data --";
            return performDivisionUsingLiteralDecimalDataHeader;
        }

        public List<decimal> GetPerformDivisionUsingLiteralDecimalData() 
        {
            //To see division working properly, you need to use a data type that supports fractional digits after the decimal point like decimal.

            decimal decimalQuotient = 7.0m / 5;

            /*For this to work, the quotient(left of the assignment operator) 
            must be of type decimal and at least one of numbers being divided 
            must also be of type decimal(both numbers can also be a decimal type).*/

            //Here are two additional examples that work equally well:

            decimal decimalQuotient1 = 7 / 5.0m;
            decimal decimalQuotient2 = 7.0m / 5.0m;

            List<decimal> decimalQuotientExamples =
                [decimalQuotient,
                 decimalQuotient1,
                 decimalQuotient2];

            return decimalQuotientExamples;
        }

        public string GetCastResultsOfIntegerDivisionHeader() 
        {
            string castResultsOfIntegerDivisionHeader = "-- Cast results of integer division --";
            return castResultsOfIntegerDivisionHeader;
        }

        public decimal GetCastResultsOfIntegerDivision() 
        {
            //Ohjelmoinnissa “truncation” tarkoittaa aina sitä, että desimaalit pudotetaan pois ilman pyöristystä

            /*What if you are not working with literal values?
            In other words, what if you need to divide two variables of type int but do not want the result truncated? 
            In that case, you must perform a data type cast from int to decimal.
            Casting is one type of data conversion that instructs the compiler to temporarily treat a value as if it were a different data type.

            To cast int to decimal, you add the cast operator before the value.
            You use the name of the data type surrounded by parentheses in front of the value to cast it.
            In this case, you would add(decimal) before the variables first and second.*/

            int first = 7;
            int second = 5;
            decimal quotient = (decimal)first / (decimal)second;

            return quotient;
        }

        public string GetDetermineRemainderAfterIntegerDivisionHeader() 
        {
            string determineRemainderAfterIntegerDivisionHeader = "-- Determine remainder after integer division --";
            return determineRemainderAfterIntegerDivisionHeader;
        }

        public List<string> GetDetermineRemainderAfterIntegerDivision() 
        {
            /*Modulus operattori % tarkoittaa:
                Jakojäännös, eli mitä jää yli, kun yksi luku jaetaan toisella.
                Eli:
                200 % 5 
                tarkoittaa:
                Kuinka monta kertaa 5 menee tasan 200:aan?
                Ja mitä jää yli?

                Laske 200 / 5 = 40
                Kerro takaisin: 40 * 5 = 200
                Vähennä alkuperäisestä: 200 - 200 = 0
                -> Jakojäännös on 0

                7 / 5 = 1 Eli 5 menee 7:ään yhden kerran
                1 * 5 = 5 
                7 - 5 = 2
                -> Jakojäännös on 2

            Tätä käytetään usein:
            tarkistamaan, onko luku jaollinen(esim. if (i % 2 == 0) → parillinen)
            tekemään jotain tietyin väliajoin silmukassa(esim.joka 100.kierros) */

            // Kun jakojäännös on 0, se tarkoittaa, että jaettava luku on jaollinen jakajalla.

            int remainder1 = 200 % 5;
            int remainder2 = 7 % 5;


            List<string> remainderExamples =
                [$"Modulus of 200 / 5 : {remainder1}",
                 $"Modulus of 7 / 5 : {remainder2}"];

            return remainderExamples;
        }

        public string GetForLoopHeader() 
        {
            string forLoopHeader = "-- For-loop --";
            return forLoopHeader;
        }

        public List<string> GetForLoop() 
        {
            //For‑silmukka, joka käy läpi luvut 1–20 ja tulostaa ilmoituksen aina kun 5 tietuetta on käsitelty
            //% on modulus‑operaattori, joka antaa jakojäännöksen.
            //i % 5 == 0 tarkoittaa:
            //→ onko i jaollinen viidellä ilman jakojäännöstä?
            //Tämä on totta arvoilla: 5, 10, 15, 20.

            List<string> lines = new List<string>();
            
            for (int i = 1; i <= 20; i++) 
            {
                lines.Add($"Käsitellään tietuetta {i}");

                if (i % 5 == 0) 
                {
                    lines.Add($"--> {i} tietuetta käsitelty!");
                }
            }

            return lines;
        }

        public string GetCSharpOrderOfOperationsHeader() 
        {
            string cSharpOrderOfOperationsHeader = "-- C# order of operations --";
            return cSharpOrderOfOperationsHeader;
        }

        public List<int> GetCSharpOrderOfOperations() 
        {
            int value1 = 3 + 4 * 5; //Järjestys: 4 * 5 +3
            int value2 = (3 + 4) * 5; //3 + 4 = 7, 7 * 5

            List<int> values = [value1, value2];

            return values;
        }

        public string GetIncrementValueHeader() 
        {
            string incrementValueHeader = "-- Increment value --";
            return incrementValueHeader;
        }

        public List<int> GetIncrementValue() 
        { 
            List<int> values = new List<int>();

            int value1 = 0;     // value is now 0.
            values.Add(value1);
            value1 = value1 + 5; // value is now 5.
            values.Add(value1);
            value1 += 5;        // value is now 10.
            values.Add(value1);

            int value2 = 0;     // value is now 0.
            values.Add(value2);
            value2 = value2 + 1; // value is now 1.
            values.Add(value2);
            value2++;           // value is now 2.
            values.Add(value2);

            return values;
        }

        public string GetIncrementAndDecrementValueHeader() 
        {
            string incrementAndDecrementValueHeader = "-- Increment and decrement value --";
            return incrementAndDecrementValueHeader;
        }

        public List<string> GetIncrementAndDecrementValue() 
        {
            List<string> values = new List<string>();

            int value = 1;

            value = value + 1;
            values.Add("First increment: " + value); // 2

            value += 1;
            values.Add("Second increment: " + value); // 3

            value++;
            values.Add("Third increment: " + value); // 4

            value = value - 1;
            values.Add("First decrement: " + value); // 3 

            value -= 1;
            values.Add("Second decrement: " + value); // 2

            value--;
            values.Add("Third decrement: " + value); // 1

            return values;
        }

        public string GetIncrementOperatorBeforeAndAfterTheValueHeader() 
        {
            string incrementOperatorBeforeAndAfterTheValueHeader = "-- Increment operator before and after the value --";
            return incrementOperatorBeforeAndAfterTheValueHeader;
        }

        public List<string> GetIncrementOperatorBeforeAndAfterTheValue() 
        { 
            List<string> values = new List<string>();

            int value = 1;
            value++;
            values.Add("First: " + value); //2
            values.Add($"Second: {value++}"); // 2
            values.Add("Third: " + value); // 3
            values.Add("Fourth: " + (++value)); // 4

            return values;

            //Notice this line of code:
            //Console.WriteLine($"Second: {value++}");

            //There's two steps to this line:

            //1.Retrieve the current value of the variable value and use that in the string interpolation operation.
            //2.Increment the value.
            //The next line of code confirms that the value was, in fact, incremented:

            //Console.WriteLine("Third: " + value);

            // In contrast, consider the last line of code:
            // Console.WriteLine("Fourth: " + (++value));

            // Here, the order of operations is switched because the++ operator is placed before the operand value.

            // 1.Increment the value.
            // 2.Retrieve the new incremented value of the variable value and use that in the string operation.
        }

        public string GetConvertFahrenheitToCelsiusHeader() 
        {
            string convertFahrenheitToCelsiusHeader = "-- Convert Fahrenheit to Celsius --";
            return convertFahrenheitToCelsiusHeader;
        }

        public string GetConvertFahrenheitToCelsius() 
        {
            // Example
            // Fahrenheit → Celsius -muunnoskaava:
            // C = (F - 32) × 5/9
            //
            // 1) Fahrenheit-asteikko alkaa 32 yksikköä Celsiusta korkeammalta → vähennetään 32
            // 2) Fahrenheit-asteikon asteet ovat pienempiä kuin Celsius-asteikon → kerrotaan murto-osalla 5/9
            //
            // Lasku vaiheittain:
            // 94 - 32 = 62
            // 62 × (5/9) ≈ 34.444...
            //
            // Lopuksi pyöristetään yhteen desimaaliin (F1), jotta tulos on siisti ja luettava.

            int fahrenheit = 94;
            decimal celsius = (fahrenheit - 32m) * (5m / 9m);

            return $"The temperature is {celsius:F1} Celsius."; // F1 = formaattimerkki.
        }
    }
}



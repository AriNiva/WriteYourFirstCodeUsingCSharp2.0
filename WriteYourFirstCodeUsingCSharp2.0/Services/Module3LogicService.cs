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

        public string GetFormatOutputUsingCharacterEscapeSequencesHeader() 
        {
            string formatOutputUsingCharacterEscapeSequencesHeader = "-- Format output using character escape sequences --";
            return formatOutputUsingCharacterEscapeSequencesHeader;
        }

        public List<string> GetFormatOutputUsingCharacterEscapeSequences() 
        {
            List<string> formatOutput =
                ["Generating invoices for customer \"Contoso Corp\" ... \n",
                 "Invoice: 1021\t\tComplete!",
                 "Invoice: 1022\t\tComplete!",
                 "\nOutput Directory:\t",
                 @"c:\invoices"];

            return formatOutput;
        }

        public string GetJapaneseInvoiceExampleHeader() 
        {
            string japaneseInvoiceExampleHeader = "-- Japanese invoice example --";
            return japaneseInvoiceExampleHeader;
        }

        public List<string> GetJapaneseInvoiceExample() 
        {
            List<string> japaneseInvoice =
                ["\n\n\u65e5\u672c\u306e\u8acb\u6c42\u66f8\u3092\u751f\u6210\u3059\u308b\u306b\u306f\uff1a\n\t",
                 @"c:\invoices\app.exe -j"];

            return japaneseInvoice;
        }

        public string GetVerbatimStringLiteralHeader() 
        {
            string verbatimStringLiteralHeader = "-- Verbatim string literal --";
            return verbatimStringLiteralHeader;
        }

        public string GetVerbatimStringLiteral() 
        {
            string verbatimStringLiteral = @"    c:\source\repos
                (this is where your code goes)";

            return verbatimStringLiteral;
        }

        public string GetUnicodeEscapeCharactersHeader() 
        {
            string unicodeEscapeCharactersHeader = "-- Unicode escape characters --";
            return unicodeEscapeCharactersHeader;
        }

        public string GetUnicodeEscapeCharacters() 
        {
            string unicodeEscapeCharacters = "\u3053\u3093\u306B\u3061\u306F World!";
            return unicodeEscapeCharacters;
        }

        public string GetConcatenateLiteralStringAndVariableHeader() 
        {
            string concatenateLiteralStringAndVariableHeader = "-- Concatenate literal string and variable --";
            return concatenateLiteralStringAndVariableHeader;
        }

        public string GetConcatenateLiteralStringAndVariable() 
        {
            string firstName = "Bob";
            string message = "Hello " + firstName;

            return message;
        }

        public string GetConcatenateMultipleVariablesAndLiteralStringsHeader() 
        {
            string concatenateMultipleVariablesAndLiteralStringsHeader = "-- Concatenate multiple variables and literal strings --";
            return concatenateMultipleVariablesAndLiteralStringsHeader;
        }

        public string GetConcatenateMultipleVariablesAndLiteralStrings() 
        {
            string firstName = "Bob";
            string greeting = "Hello";
            string message = greeting + " " + firstName + "!";

            return message;
        }

        public string GetAvoidIntermediateVariablesConcatenateHeader() 
        {
            string avoidIntermediateVariablesConcatenateHeader = "-- Avoid intermediate variables concatenate";
            return avoidIntermediateVariablesConcatenateHeader;
        }

        public string GetAvoidIntermediateVariablesConcatenate() 
        {
            string firstName = "Bob";
            string greeting = "Hello";

            return greeting + " " + firstName + "!";
        }

        public string GetCombineStringsUsingStringInterpolationHeader() 
        {
            string combineStringsUsingStringInterpolationHeader = "-- Combine strings using string interpolation --";
            return combineStringsUsingStringInterpolationHeader;
        }

        public string GetCombineStringsUsingStringInterpolation() 
        {
            string greeting = "Hello";
            string firstName = "Bob";
            string message = $"{greeting} {firstName}";

            return message;
        }

        public string GetUseStringInterpolationToCombineLiteralStringAndVariableValueHeader() 
        {
            string useStringInterpolationToCombineLiteralStringAndVariableValueHeader = "-- Use string interpolation to combine literal string and variable value";
            return useStringInterpolationToCombineLiteralStringAndVariableValueHeader;
        }

        public string GetUseStringInterpolationToCombineLiteralStringAndVariableValue() 
        {
            string firstName = "Bob";
            string message = $"Hello {firstName}!";

            return message;
        }

        public string GetUseStringInterpolationWithMultipleVariablesAndLiteralStringsHeader() 
        {
            string useStringInterpolationWithMultipleVariablesAndLiteralStringsHeader = "-- Use string interpolation with multiple variables and literal strings --";
            return useStringInterpolationWithMultipleVariablesAndLiteralStringsHeader;
        }

        public string GetUseStringInterpolationWithMultipleVariablesAndLiteralStrings() 
        {
            int version = 11;
            string updateText = "Update to Windows";
            string message = $"{updateText} {version}!";

            return message;
        }

        public string GetAvoidIntermediateVariablesStringInterpolationHeader() 
        {
            string avoidIntermediateVariablesStringInterpolationHeader = "-- Avoid intermediate variables string interpolation --";
            return avoidIntermediateVariablesStringInterpolationHeader;
        }

        public string GetAvoidIntermediateVariablesStringInterpolation() 
        {
            int version = 11;
            string updateText = "Update to Windows";

            return $"{updateText} {version}!";
        }

        public string GetCombineVerbatimLiteralsAndStringInterpolationHeader() 
        {
            string combineVerbatimLiteralsAndStringInterpolationHeader = "-- Combine verbatim literals and string interpolation --";
            return combineVerbatimLiteralsAndStringInterpolationHeader;
        }

        public string GetCombineVerbatimLiteralsAndStringInterpolation() 
        {
            string projectName = "First-Project";
            return $@"C:\Output\{projectName}\Data";
        }

        public string GetChallenge3Header() 
        {
            string challenge3Header = "-- Challenge 3 --";
            return challenge3Header;
        }

        public List<string> GetChallenge3() 
        {
            string projectName = "ACME";
            string englishLocation = $@"c:\Exercise\{projectName}\data.txt";
            string russianMessage = "\u041f\u043e\u0441\u043c\u043e\u0442\u0440\u0435\u0442\u044c \u0440\u0443\u0441\u0441\u043a\u0438\u0439 \u0432\u044b\u0432\u043e\u0434";
            string russianLocation = $@"c:\Exercise\{projectName}\ru-RU\data.txt";

            List<string> challenge3 =
                [$"View English output:\n\t{englishLocation}\n",
                 $"{russianMessage}:\n\t{russianLocation}\n"];

            return challenge3;
        }
    }
}

        

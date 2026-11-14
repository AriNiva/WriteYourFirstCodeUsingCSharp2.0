using WriteYourFirstCodeUsingCSharp2._0.Services;

namespace WriteYourFirstCodeUsingCSharp2._0.Tests
{
    /*Module 3:n testeissä on käytetty escape sequenceja
    (\n, \t, \", \\ ja \u) odotetuissa arvoissa, koska moduulin tarkoitus
    on nimenomaan opettaa ja testata näitä ominaisuuksia.*/
    public class Module3LogicServiceTests
    {
        [Fact]
        public void GetModule3Header_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module3LogicService();

            // Act
            var result = service.GetModule3Header();

            // Assert
            Assert.Equal("Module 3: Perform basic string formatting in C#.", result);
        }

        [Fact]
        public void GetCharacterEscapeSequencesHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module3LogicService();

            // Act
            var result = service.GetCharacterEscapeSequencesHeader();

            // Assert
            Assert.Equal("-- Character escape sequences --", result);
        }

        [Fact]
        public void GetCharacterEscapeSequences_Returns_Correct_List() 
        {
            // Arrange
            var service = new Module3LogicService();

            // Act
            var lines = service.GetCharacterEscapeSequences();

            // Assert
            Assert.Collection(lines,
                line => Assert.Equal("Hello\nWorld!", line),
                line => Assert.Equal("Hello\tWorld!", line),
                line => Assert.Equal("Hello \"World\"", line),
                line => Assert.Equal("c:\\source\\repos", line)); 
        }

        [Fact]
        public void GetFormatOutputUsingCharacterEscapeSequencesHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module3LogicService();

            // Act
            var result = service.GetFormatOutputUsingCharacterEscapeSequencesHeader();

            // Assert
            Assert.Equal("-- Format output using character escape sequences --", result);
        }

        [Fact]
        public void GetFormatOutputUsingCharacterEscapeSequences_Returns_Correct_List() 
        { 
            // Arrange
            var service = new Module3LogicService();

            // Act
            var lines = service.GetFormatOutputUsingCharacterEscapeSequences();

            // Assert 
            Assert.Collection(lines,
                line => Assert.Equal("Generating invoices for customer \"Contoso Corp\" ... \n", line),
                line => Assert.Equal("Invoice: 1021\t\tComplete!", line),
                line => Assert.Equal("Invoice: 1022\t\tComplete!", line),
                line => Assert.Equal("\nOutput Directory:\t", line),
                line => Assert.Equal(@"c:\invoices", line));
        }

        [Fact]
        public void GetJapaneseInvoiceExampleHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module3LogicService();

            // Act
            var result = service.GetJapaneseInvoiceExampleHeader();

            // Assert
            Assert.Equal("-- Japanese invoice example --", result);
        }

        [Fact]
        public void GetJapaneseInvoiceExample_Returns_Correct_List() 
        {
            // Arrange
            var service = new Module3LogicService();

            // Act
            var lines = service.GetJapaneseInvoiceExample();

            // Assert
            Assert.Collection(lines,
                line => Assert.Equal("\n\n\u65e5\u672c\u306e\u8acb\u6c42\u66f8\u3092\u751f\u6210\u3059\u308b\u306b\u306f\uff1a\n\t", line),
                line => Assert.Equal(@"c:\invoices\app.exe -j", line));
        }

        [Fact]
        public void GetVerbatimStringLiteralHeader_Returns_Correct_String() 
        { 
            // Arrange
            var service = new Module3LogicService();

            // Act
            var result = service.GetVerbatimStringLiteralHeader();

            // Assert
            Assert.Equal("-- Verbatim string literal --", result);
        }

        [Fact]
        public void GetVerbatimStringLiteral_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module3LogicService();

            // Act
            var result = service.GetVerbatimStringLiteral();

            // Assert
            Assert.Equal(@"    c:\source\repos
                (this is where your code goes)", result);
        }

        [Fact]
        public void GetUnicodeEscapeCharactersHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module3LogicService();

            // Act
            var result = service.GetUnicodeEscapeCharactersHeader();

            // Assert
            Assert.Equal("-- Unicode escape characters --", result);
        }

        [Fact]
        public void GetUnicodeEscapeCharacters_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module3LogicService();

            // Act
            var result = service.GetUnicodeEscapeCharacters();

            // Assert
            Assert.Equal("\u3053\u3093\u306B\u3061\u306F World!", result);
        }

        [Fact]
        public void GetConcatenateLiteralStringAndVariableHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module3LogicService();

            // Act
            var result = service.GetConcatenateLiteralStringAndVariableHeader();

            // Assert
            Assert.Equal("-- Concatenate literal string and variable --", result);
        }

        [Fact]
        public void GetConcatenateLiteralStringAndVariable_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module3LogicService();

            // Act
            var result = service.GetConcatenateLiteralStringAndVariable();

            // Assert
            Assert.Equal("Hello Bob", result);
        }

        [Fact]
        public void GetConcatenateMultipleVariablesAndLiteralStringsHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module3LogicService();

            // Act
            var result = service.GetConcatenateMultipleVariablesAndLiteralStringsHeader();

            // Assert
            Assert.Equal("-- Concatenate multiple variables and literal strings --", result);
        }

        [Fact]
        public void GetConcatenateMultipleVariablesAndLiteralStrings_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module3LogicService();

            // Act
            var result = service.GetConcatenateMultipleVariablesAndLiteralStrings();

            // Assert
            Assert.Equal("Hello Bob!", result);
        }

        [Fact]
        public void GetAvoidIntermediateVariablesConcatenateHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module3LogicService();

            // Act
            var result = service.GetAvoidIntermediateVariablesConcatenateHeader();

            // Assert
            Assert.Equal("-- Avoid intermediate variables concatenate", result);
        }

        [Fact]
        public void GetAvoidIntermediateVariablesConcatenate_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module3LogicService();

            // Act
            var result = service.GetAvoidIntermediateVariablesConcatenate();

            // Assert
            Assert.Equal("Hello Bob!", result);
        }

        [Fact]
        public void GetCombineStringsUsingStringInterpolationHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module3LogicService();

            // Act
            var result = service.GetCombineStringsUsingStringInterpolationHeader();

            // Assert
            Assert.Equal("-- Combine strings using string interpolation --", result);
        }

        [Fact]
        public void GetCombineStringsUsingStringInterpolation_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module3LogicService();

            // Act
            var result = service.GetCombineStringsUsingStringInterpolation();

            // Assert
            Assert.Equal("Hello Bob", result);
        }

        [Fact]
        public void GetUseStringInterpolationToCombineLiteralStringAndVariableValueHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module3LogicService();

            // Act
            var result = service.GetUseStringInterpolationToCombineLiteralStringAndVariableValueHeader();

            // Assert
            Assert.Equal("-- Use string interpolation to combine literal string and variable value", result);
        }

        [Fact]
        public void GetUseStringInterpolationToCombineLiteralStringAndVariableValue_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module3LogicService();

            // Act
            var result = service.GetUseStringInterpolationToCombineLiteralStringAndVariableValue();

            // Assert
            Assert.Equal("Hello Bob!", result);
        }

        [Fact]
        public void GetUseStringInterpolationWithMultipleVariablesAndLiteralStringsHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module3LogicService();

            // Act
            var result = service.GetUseStringInterpolationWithMultipleVariablesAndLiteralStringsHeader();

            // Assert
            Assert.Equal("-- Use string interpolation with multiple variables and literal strings --", result);
        }

        [Fact]
        public void GetUseStringInterpolationWithMultipleVariablesAndLiteralStrings_Returns_Correct_String() 
        { 
            // Arrange
            var service = new Module3LogicService();

            // Act
            var result = service.GetUseStringInterpolationWithMultipleVariablesAndLiteralStrings();

            // Assert
            Assert.Equal("Update to Windows 11!", result);
        }

        [Fact]
        public void GetAvoidIntermediateVariablesStringInterpolationHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module3LogicService();

            // Act
            var result = service.GetAvoidIntermediateVariablesStringInterpolationHeader();

            // Assert
            Assert.Equal("-- Avoid intermediate variables string interpolation --", result);
        }

        [Fact]
        public void GetAvoidIntermediateVariablesStringInterpolation_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module3LogicService();

            // Act
            var result = service.GetAvoidIntermediateVariablesStringInterpolation();

            // Assert
            Assert.Equal("Update to Windows 11!", result);
        }

        [Fact]
        public void GetCombineVerbatimLiteralsAndStringInterpolationHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module3LogicService();

            // Act
            var result = service.GetCombineVerbatimLiteralsAndStringInterpolationHeader();

            // Assert
            Assert.Equal("-- Combine verbatim literals and string interpolation --", result);
        }

        [Fact]
        public void GetCombineVerbatimLiteralsAndStringInterpolation_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module3LogicService();

            // Act
            var result = service.GetCombineVerbatimLiteralsAndStringInterpolation();

            // Assert
            Assert.Equal($@"C:\Output\First-Project\Data", result);
        }

        [Fact]
        public void GetChallenge3Header_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module3LogicService();

            // Act
            var result = service.GetChallenge3Header();

            // Assert
            Assert.Equal("-- Challenge 3 --", result);
        }

        [Fact]
        public void GetChallenge3_Returns_Correct_List()
        {
            // Arrange
            var service = new Module3LogicService();

            // Act
            var lines = service.GetChallenge3();

            // Assert
            Assert.Collection(lines,
                line => Assert.Equal("View English output:\n\tc:\\Exercise\\ACME\\data.txt\n", line),
                line => Assert.Equal("Посмотреть русский вывод:\n\tc:\\Exercise\\ACME\\ru-RU\\data.txt\n", line));
        } 
    }
}

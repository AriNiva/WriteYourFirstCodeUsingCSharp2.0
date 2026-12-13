using WriteYourFirstCodeUsingCSharp2._0.Services;

namespace WriteYourFirstCodeUsingCSharp2._0.Tests
{
    public class Module4LogicServiceTests
    {
        [Fact]
        public void GetModule4Header_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module4LogicService();

            // Act
            var result = service.GetModule4Header();

            // Assert
            Assert.Equal("Module 4: Perform basic operations on numbers in C#", result);
        }

        [Fact]
        public void GetAddTwoNumericValuesHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module4LogicService();

            // Act
            var result = service.GetAddTwoNumericValuesHeader();

            // Assert
            Assert.Equal("-- Add two numeric values --", result);
        }

        [Fact]
        public void GetAddTwoNumericValues_Returns_Correct_Int() 
        {
            // Arrange
            var service = new Module4LogicService();

            // Act
            var result = service.GetAddTwoNumericValues();

            // Assert
            Assert.Equal(19, result);
        }

        [Fact]
        public void GetMixDataTypesToForceImplicitTypeConversionsHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module4LogicService();

            // Act
            var result = service.GetMixDataTypesToForceImplicitTypeConversionsHeader();

            // Assert
            Assert.Equal("-- Mix data types to force implicit type conversions --", result);
        }

        [Fact]
        public void GetMixDataTypesToForceImplicitTypeConversions_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module4LogicService();

            // Act
            var result = service.GetMixDataTypesToForceImplicitTypeConversions();

            // Assert
            Assert.Equal("Bob sold 7 widgets.", result);
        }

        [Fact]
        public void GetMoreAdvancedCaseOfAddingNumbersAndConcatenatingStringsHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module4LogicService();

            // Act
            var result = service.GetMoreAdvancedCaseOfAddingNumbersAndConcatenatingStringsHeader();

            // Assert
            Assert.Equal("-- More advanced case of adding numbers and concatenating strings --", result);
        }

        [Fact]
        public void GetMoreAdvancedCaseOfAddingNumbersAndConcatenatingStrings_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module4LogicService();

            // Act
            var result = service.GetMoreAdvancedCaseOfAddingNumbersAndConcatenatingStrings();

            // Assert
            Assert.Equal("Bob sold 77 widgets.", result);
        }

        [Fact]
        public void GetAddParenthesesToClarifyYourIntentionToTheCompilerHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module4LogicService();

            // Act
            var result = service.GetAddParenthesesToClarifyYourIntentionToTheCompilerHeader();

            // Assert
            Assert.Equal("-- Add parentheses to clarify your intention to the compiler --", result);
        }

        [Fact]
        public void GetAddParenthesesToClarifyYourIntentionToTheCompiler_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module4LogicService();

            // Act
            var result = service.GetAddParenthesesToClarifyYourIntentionToTheCompiler();

            // Assert
            Assert.Equal("Bob sold 14 widgets.", result);
        }

        [Fact]
        public void GetPerformBasicMathOperationsHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module4LogicService();

            // Act
            var result = service.GetPerformBasicMathOperationsHeader();

            // Assert
            Assert.Equal("-- Perform basic math operations --", result);
        }

        [Fact]
        public void GetPerformBasicMathOperations_Returns_Correct_List() 
        {
            // Arrange
            var service = new Module4LogicService();

            // Act
            var lines = service.GetPerformBasicMathOperations();

            // Assert
            Assert.Collection(lines,
                line => Assert.Equal("Sum: 12", line),
                line => Assert.Equal("Difference: 2", line),
                line => Assert.Equal("Product: 35", line),
                line => Assert.Equal("Quotient: 1", line));
        }

        [Fact]
        public void GetPerformDivisionUsingLiteralDecimalDataHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module4LogicService();

            // Act
            var result = service.GetPerformDivisionUsingLiteralDecimalDataHeader();

            // Assert
            Assert.Equal("-- Perform division using literal decimal data --", result);
        }

        [Fact]
        public void GetPerformDivisionUsingLiteralDecimalData_Returns_Correct_List() 
        {
            // Arrange
            var service = new Module4LogicService();

            // Act
            var lines = service.GetPerformDivisionUsingLiteralDecimalData();

            // Assert
            Assert.Collection(lines,
                line => Assert.Equal(1.4m, line),
                line => Assert.Equal(1.4m, line),
                line => Assert.Equal(1.4m, line));
        }

        [Fact]
        public void GetCastResultsOfIntegerDivisionHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module4LogicService();

            // Act
            var result = service.GetCastResultsOfIntegerDivisionHeader();

            // Assert
            Assert.Equal("-- Cast results of integer division --", result);
        }

        [Fact]
        public void GetCastResultsOfIntegerDivision_Returns_Correct_Quotient() 
        {
            // Arrange
            var service = new Module4LogicService();

            // Act
            var result = service.GetCastResultsOfIntegerDivision();

            // Assert
            Assert.Equal(1.4m, result);
        }

        [Fact]
        public void GetDetermineRemainderAfterIntegerDivisionHeader_Returns_Correct_String() 
        {  
            // Arrange
            var service = new Module4LogicService();

            // Act
            var result = service.GetDetermineRemainderAfterIntegerDivisionHeader();

            // Assert
            Assert.Equal("-- Determine remainder after integer division --", result);
        }

        [Fact]
        public void GetDetermineRemainderAfterIntegerDivision_Returns_Correct_List() 
        {
            // Arrange
            var service = new Module4LogicService();

            // Act
            var lines = service.GetDetermineRemainderAfterIntegerDivision();

            // Assert
            Assert.Collection(lines,
                line => Assert.Equal("Modulus of 200 / 5 : 0", line),
                line => Assert.Equal("Modulus of 7 / 5 : 2", line));
        }

        [Fact]
        public void GetForLoopHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module4LogicService();

            // Act
            var result = service.GetForLoopHeader();

            // Assert
            Assert.Equal("-- For-loop --", result);
        }

        [Fact]
        public void GetForLoop_Returns_Correct_List() 
        {
            // Arrange
            var service = new Module4LogicService();

            // Act
            var lines = service.GetForLoop();

            // Assert
            Assert.Contains("Käsitellään tietuetta 1", lines);
            Assert.Contains("Käsitellään tietuetta 20", lines);

            Assert.Contains("--> 5 tietuetta käsitelty!", lines);
            Assert.Contains("--> 10 tietuetta käsitelty!", lines);
            Assert.Contains("--> 15 tietuetta käsitelty!", lines);
            Assert.Contains("--> 20 tietuetta käsitelty!", lines);

            Assert.Equal(24, lines.Count);
        }

        [Fact]
        public void GetCSharpOrderOfOperationsHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module4LogicService();

            // Act
            var result = service.GetCSharpOrderOfOperationsHeader();

            // Assert
            Assert.Equal("-- C# order of operations --", result);
        }

        [Fact]
        public void GetCSharpOrderOfOperations_Returns_Correct_List_Of_Values() 
        {
            // Arrange
            var service = new Module4LogicService();

            // Act
            var values = service.GetCSharpOrderOfOperations();

            // Assert
            Assert.Collection(values,
                value => Assert.Equal(23, value),
                value => Assert.Equal(35, value));
        }

        [Fact]
        public void GetIncrementValueHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module4LogicService();

            // Act
            var result = service.GetIncrementValueHeader();

            // Assert
            Assert.Equal("-- Increment value --", result);
        }

        [Fact]
        public void GetIncrementValue_Returns_Correct_List_Of_Values() 
        {
            // Arrange
            var service = new Module4LogicService();

            // Act
            var values = service.GetIncrementValue();

            // Assert
            Assert.Collection(values,
                value => Assert.Equal(0, value),
                value => Assert.Equal(5, value),
                value => Assert.Equal(10, value),
                value => Assert.Equal(0, value),
                value => Assert.Equal(1, value),
                value => Assert.Equal(2, value));
        }

        [Fact]
        public void GetIncrementAndDecrementValueHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module4LogicService();

            // Act
            var result = service.GetIncrementAndDecrementValueHeader();

            // Assert
            Assert.Equal("-- Increment and decrement value --", result);
        }

        [Fact]
        public void GetIncrementAndDecrementValue_Returns_Correct_List_Of_Values() 
        {
            // Arrange
            var service = new Module4LogicService();

            // Act
            var values = service.GetIncrementAndDecrementValue();

            // Assert
            Assert.Collection(values,
                value => Assert.Equal("First increment: 2", value),
                value => Assert.Equal("Second increment: 3", value),
                value => Assert.Equal("Third increment: 4", value),
                value => Assert.Equal("First decrement: 3", value),
                value => Assert.Equal("Second decrement: 2", value),
                value => Assert.Equal("Third decrement: 1", value));
        }

        [Fact]
        public void GetIncrementOperatorBeforeAndAfterTheValueHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module4LogicService();

            // Act
            var result = service.GetIncrementOperatorBeforeAndAfterTheValueHeader();

            // Assert
            Assert.Equal("-- Increment operator before and after the value --", result);
        }

        [Fact]
        public void GetIncrementOperatorBeforeAndAfterTheValue_Returns_Correct_List_Of_Values() 
        {
            // Arrange
            var service = new Module4LogicService();

            // Act
            var values = service.GetIncrementOperatorBeforeAndAfterTheValue();

            // Assert
            Assert.Collection(values,
                value => Assert.Equal("First: 2", value),
                value => Assert.Equal("Second: 2", value),
                value => Assert.Equal("Third: 3", value),
                value => Assert.Equal("Fourth: 4", value)); 
        }

        [Fact]
        public void GetConvertFahrenheitToCelsiusHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module4LogicService();

            // Act
            var result = service.GetConvertFahrenheitToCelsiusHeader();

            // Assert
            Assert.Equal("-- Convert Fahrenheit to Celsius --", result);
        }

        [Fact]
        public void GetConvertFahrenheitToCelsius_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module4LogicService();

            // Act
            var result = service.GetConvertFahrenheitToCelsius();

            // Assert
            Assert.Equal("The temperature is 34,4 Celsius.", result);
        }
    }
}

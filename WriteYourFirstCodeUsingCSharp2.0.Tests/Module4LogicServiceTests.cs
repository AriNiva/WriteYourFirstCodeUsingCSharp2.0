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

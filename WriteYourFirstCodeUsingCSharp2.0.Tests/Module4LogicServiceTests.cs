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
    }
}

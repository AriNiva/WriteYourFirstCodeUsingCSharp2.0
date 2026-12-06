
using WriteYourFirstCodeUsingCSharp2._0.Services;

namespace WriteYourFirstCodeUsingCSharp2._0.Tests
{
    public class Module2LogicServiceTests
    {
        [Fact]
        public void GetModule2Header_Returns_Correct_String() 
        { 
            // Arrange
            var service = new Module2LogicService();

            // Act
            var result = service.GetModule2Header();

            // Assert
            Assert.Equal("Module 2: Store and retrieve data using literal and variable values in C#", result);
        }

        [Fact]
        public void GetFloatLiteralHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module2LogicService();

            // Act
            var result = service.GetFloatLiteralHeader();

            // Assert
            Assert.Equal("-- Print float literals --", result);
        }

        [Fact]
        public void GetFloatLiteral_Returns_Correct_Float() 
        {
            // Arrange
            var service = new Module2LogicService();

            // Act
            var result = service.GetFloatLiteral();

            // Assert
            Assert.Equal(0.25F, result);
        }

        [Fact]
        public void GetDoubleLiteralHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module2LogicService();

            // Act
            var result = service.GetDoubleLiteralHeader();

            // Assert
            Assert.Equal("-- Print double literals --", result);
        }

        [Fact]
        public void GetDoubleLiteral_Returns_Correct_Double() 
        {
            // Arrange
            var service = new Module2LogicService();

            // Act
            var result = service.GetDoubleLiteral();

            // Assert
            Assert.Equal(2.625,result);
        }

        [Fact]
        public void GetDecimalLiteralHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module2LogicService();

            // Act
            var result = service.GetDecimalLiteralHeader();

            // Assert
            Assert.Equal("--Print decimal literals --", result);
        }

        [Fact]
        public void GetDecimalLiteral_Returns_Correct_Decimal() 
        {
            // Arrange
            var service = new Module2LogicService();

            // Act
            var result = service.GetDecimalLiteral();

            // Assert
            Assert.Equal(12.39816m, result);
        }

        [Fact]
        public void GetBoolLiteralsHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module2LogicService(); 

            // Act
            var result = service.GetBoolLiteralsHeader();

            // Assert
            Assert.Equal("-- Print bool literals --", result);
        }

        [Fact]
        public void GetBoolLiterals_Return_Correct_Bools() 
        {
            // Arrange
            var service = new Module2LogicService();

            // Act
            var values = service.GetBoolLiterals();

            // Assert
            Assert.Collection(values,
                value => Assert.True(value),
                value => Assert.False(value));
            
        }

        [Fact]
        public void GetVariableExamplesHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module2LogicService();

            // Act 
            var result = service.GetVariableExamplesHeader();

            // Assert
            Assert.Equal("-- Print variable examples --", result);
        }

        [Fact]
        public void GetVariableExamples_Returns_Correct_Variables() 
        {
            // Arrange
            var service = new Module2LogicService();

            // Act
            var lines = service.GetVariableExamples();

            // Assert
            Assert.Collection(lines,
                line => Assert.Equal("Ari", line),
                line => Assert.Equal("y", line),
                line => Assert.Equal("5", line),
                line => Assert.Equal("1,25", line),
                line => Assert.Equal("True", line)); 
        }

        [Fact]
        public void GetDeclareAndAssignVariableValueHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module2LogicService();

            // Act
            var result = service.GetDeclareAndAssignVariableValueHeader();

            // Assert
            Assert.Equal("-- Declare and assign variable value --", result);
        }

        [Fact]
        public void GetDeclareAndAssignVariableValue_Returns_Correct_Value() 
        {
            // Arrange
            var service = new Module2LogicService();

            // Act
            var result = service.GetDeclareAndAssignVariableValue();

            // Assert
            Assert.Equal("Bob", result);
        }

        [Fact]
        public void GetReUseAndReAssignVariableHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module2LogicService();

            // Act
            var result = service.GetReUseAndReAssignVariableHeader();

            // Assert
            Assert.Equal("-- Reuse and reassign variable --", result);
        }

        [Fact]
        public void GetReUseAndReAssignVariable_Returns_Correct_List() 
        {
            // Arrange
            var service = new Module2LogicService();

            // Act 
            var lines = service.GetReUseAndReAssignVariable();

            // Assert
            Assert.Collection(lines,
                line => Assert.Equal("Bob", line),
                line => Assert.Equal("Liem", line),
                line => Assert.Equal("Isabella", line),
                line => Assert.Equal("Yasmin", line)); 
        }

        [Fact]
        public void GetInitializeVariableHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module2LogicService();

            // Act
            var result = service.GetInitializeVariableHeader();

            // Assert
            Assert.Equal("-- Initialize variable --", result);
        }

        [Fact]
        public void GetInitializeVariable_Returns_Correct_String() 
        { 
            // Arrange
            var service = new Module2LogicService();

            // Act 
            var result = service.GetInitializeVariable();

            // Assert
            Assert.Equal("Bob", result);
        }

        [Fact]
        public void GetImplicitlyTypedVariablesHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module2LogicService();

            // Act
            var result = service.GetImplicitlyTypedVariablesHeader();

            // Assert
            Assert.Equal("-- Print implicitly typed variables --", result);
        }

        [Fact]
        public void GetImplicitlyTypedVariables_Returns_Correct_List() 
        {
            // Arrange
            var service = new Module2LogicService();

            // Act
            var lines = service.GetImplicitlyTypedVariables();

            // Assert
            Assert.Collection(lines,
                line => Assert.Equal("Hello World!", line),
                line => Assert.Equal("1", line)); 
        }

        [Fact]
        public void GetChallenge2Header_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module2LogicService();

            // Act 
            var result = service.GetChallenge2Header();

            // Assert
            Assert.Equal("-- Challenge 2 --", result);
        }

        [Fact]
        public void GetChallenge2_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module2LogicService();

            var result = service.GetChallenge2();

            // Assert
            Assert.Equal("Hello Bob. You have 3 messages in your inbox. The temperature is 34,4 celsius.", result);
        }
    }
}

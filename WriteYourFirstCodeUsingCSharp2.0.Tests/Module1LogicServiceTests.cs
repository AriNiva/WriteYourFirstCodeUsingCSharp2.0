using WriteYourFirstCodeUsingCSharp2._0.Services;

namespace WriteYourFirstCodeUsingCSharp2._0.Tests
{
    public class Module1LogicServiceTests
    {
        [Fact]
        public void GetModule1Header_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module1LogicService();

            // Act
            var result = service.GetModule1Header();

            // Assert
            Assert.Equal("Module 1: Write your first C# code.", result);
        }

        [Fact]
        public void GetExample1Header_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module1LogicService();

            // Act
            var result = service.GetExample1Header();

            // Assert
            Assert.Equal("-- Example 1 --", result);
        }

        [Fact]
        public void GetExample1_Returns_Correct_List() 
        {
            // Arrange
            var service = new Module1LogicService();

            // Act
            var lines = service.GetExample1();

            // Assert
            Assert.Collection(lines,
                line => Assert.Equal("Run your first code", line),
                line => Assert.Equal("Hello, World!", line)); 
        }

        [Fact]
        public void GetExample2Header_Returns_Correct_String() 
        { 
            // Arrange
            var service = new Module1LogicService();

            // Act
            var result = service.GetExample2Header();

            // Assert
            Assert.Equal("-- Example 2 --", result);
        }

        [Fact]
        public void GetExample2_Returns_Correct_String() 
        { 
            // Arrange
            var service = new Module1LogicService();

            // Act 
            var result = service.GetExample2();

            // Assert
            Assert.Equal("Congratulations! You wrote your first lines of code.", result);
        }

        [Fact]
        public void GetExample3Header_Returns_Correct_String() 
        { 
            // Arrange
            var service = new Module1LogicService();

            // Act
            var result = service.GetExample3Header();

            // Assert
            Assert.Equal("-- Example 3 --", result);
        }

        [Fact]
        public void GetExample3_Returns_Correct_List() 
        {
            // Arrange
            var service = new Module1LogicService();

            // Act
            var lines = service.GetExample3();

            // Assert
            Assert.Collection(lines,
                line => Assert.Equal("Congratulations!", line),
                line => Assert.Equal("You wrote your first lines of code.", line)); 
        }

        [Fact]
        public void GetChallengeHeader_Returns_Correct_String() 
        {
            // Arrange
            var service = new Module1LogicService();

            // Act
            var result = service.GetChallengeHeader();

            // Assert
            Assert.Equal("-- Challenge --", result);
        }

        [Fact]
        public void GetChallenge_Returns_Correct_List() 
        { 
            // Arrange
            var service = new Module1LogicService();

            // Act 
            var lines = service.GetChallenge();

            // Assert
            Assert.Collection(lines,
                line => Assert.Equal("This is the first line", line),
                line => Assert.Equal("This is the second line", line));
        }
    }
}



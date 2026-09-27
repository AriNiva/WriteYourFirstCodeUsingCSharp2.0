
using WriteYourFirstCodeUsingCSharp2._0.Services;

namespace WriteYourFirstCodeUsingCSharp2._0.Tests
{
    public class LearningPathLogicServiceTests
    {
        [Fact]
        public void GetLearningPathName_Returns_Correct_String() 
        {
            // Testi varmistaa, että logiikkapalvelu palauttaa odotetun merkkijonon.

            // Arrange
            var service = new LearningPathLogicService();

            // Act
            var result = service.GetLearningPathName();

            // Assert
            Assert.Equal("Write your first code using C# (Get started with C#, Part 1)", result);
        }
    }
}

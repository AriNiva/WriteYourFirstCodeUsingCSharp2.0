using WriteYourFirstCodeUsingCSharp2._0.Interfaces;

namespace WriteYourFirstCodeUsingCSharp2._0.Services
{
    // Palauttaa stringin
    // Toteuttaa logiikkarajapinnan

    internal class LearningPathLogicService : ILearningPathLogic
    {
        public string GetLearningPathName()
        {
            string learningPathName = "Write your first code using C# (Get started with C#, Part 1)";

            return learningPathName;
        }
    }
}

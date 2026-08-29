using WriteYourFirstCodeUsingCSharp2._0.Interfaces;

namespace WriteYourFirstCodeUsingCSharp2._0.UI
{
    internal class LearningPathUI(ILearningPathLogic logic)
    {
        // UI tulostaa
        // UI ei tee logiikkaa
        // UI ei toteuta logiikkarajapintaa
        // UI käyttää Serviceä konstruktorin kautta

        public void Execute()
        {
            string learningPath = logic.GetLearningPathName();
            Console.WriteLine(learningPath);
            Console.WriteLine();
        }
    }
}

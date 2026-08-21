using Microsoft.Extensions.DependencyInjection;
using WriteYourFirstCodeUsingCSharp2._0.Interfaces;
using WriteYourFirstCodeUsingCSharp2._0.Services;
using WriteYourFirstCodeUsingCSharp2._0.UI;

namespace WriteYourFirstCodeUsingCSharp2._0
{
    internal class Program
    {
        // Microsoftin virallinen DI-malli
        // UI saa palvelun DI-säiliöstä
        // Service ei tiedä UI:sta mitään
        static void Main(string[] args)
        {
            var serviceProvider = new ServiceCollection()
            .AddTransient<ILearningPathLogic, LearningPathLogicService>()
            .AddTransient<LearningPathUI>()
            .BuildServiceProvider();

            var learningPathUI = serviceProvider.GetRequiredService<LearningPathUI>();
            learningPathUI.Execute();
        }
    }
}

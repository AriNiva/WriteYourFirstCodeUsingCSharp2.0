using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WriteYourFirstCodeUsingCSharp2._0.Interfaces;
using WriteYourFirstCodeUsingCSharp2._0.Services;
using WriteYourFirstCodeUsingCSharp2._0.UI;

namespace WriteYourFirstCodeUsingCSharp2._0
{
    internal class Program 
    { 
        static async Task Main(string[] args) 
        { 
            HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

            builder.Services.AddTransient<ILearningPathLogic, LearningPathLogicService>();
            builder.Services.AddTransient<LearningPathUI>();

            using IHost host = builder.Build();

            LearningPathUI learningPathUI = host.Services.GetRequiredService<LearningPathUI>();
            learningPathUI.Execute();

            await host.RunAsync();
        }
    }
}

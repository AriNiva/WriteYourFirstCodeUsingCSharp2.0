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
            builder.Services.AddTransient<IModule1Logic, Module1LogicService>();
            builder.Services.AddTransient<Module1UI>();

            using IHost host = builder.Build();

            LearningPathUI learningPathUI = host.Services.GetRequiredService<LearningPathUI>();
            learningPathUI.Execute();

            Module1UI module1UI = host.Services.GetRequiredService<Module1UI>();
            module1UI.Execute();

            await host.RunAsync();
        }
    }
}

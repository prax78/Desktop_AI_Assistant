using Desktop_Assistant.Plugins;
using Desktop_Assistant.Services;
using HighlightBlazor;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

namespace Desktop_Assistant
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();
            builder.Services.AddSingleton<Kernel>(sp =>
            {
                var builder = Kernel.CreateBuilder();

                // Register your plugin here
                builder.Plugins.AddFromType<ExecutePowerShellPlugin>(); // Replace with your actual plugin class

                return builder.Build();
            });
            builder.Services.AddSingleton<IChatCompletionService>(sp =>
             new GeminiChatService(
                 Environment.GetEnvironmentVariable("GEMINI_API") ?? "",
                 "gemini-2.5-flash"));
            builder.Services.AddSingleton<ChatService>();


#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
         
#endif

            return builder.Build();
        }
    }
}

using Desktop_Assistant.Plugins;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Desktop_Assistant.Services
{
    public class ChatService
    {
        private readonly IChatCompletionService _chatService;
        private readonly Kernel _kernel;
        private readonly ChatHistory _chatHistory;

        public ChatService(IChatCompletionService chatService)
        {
            _chatService = chatService;

            // ✅ Manually construct the kernel to avoid scheme resolution
            var services = new ServiceCollection();
            services.AddSingleton<IChatCompletionService>(_chatService);
            var serviceProvider = services.BuildServiceProvider();

            _kernel = new Kernel(serviceProvider);

            // ✅ Register tool plugins
            _kernel.Plugins.AddFromType<ExecutePowerShellPlugin>();

            _chatHistory = new ChatHistory();
        }

        public async Task<string> GetResponseAsync(string userInput)
        {
            _chatHistory.AddUserMessage(userInput);

            var result = await _chatService.GetChatMessageContentAsync(
                chatHistory: _chatHistory,
                kernel: _kernel,
                executionSettings: null,
                cancellationToken: CancellationToken.None);

            _chatHistory.AddMessage(result.Role, result.Content);
            return result.Content;
        }
    }
}
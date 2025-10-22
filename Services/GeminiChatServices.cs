using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

namespace Desktop_Assistant.Services
{
    public class GeminiChatService : IChatCompletionService
    {
        private readonly string _apiKey;
        private readonly string _model;
        private readonly HttpClient _httpClient;

        public GeminiChatService(string apiKey, string model)
        {
            _apiKey = apiKey;
            _model = model;
            _httpClient = new HttpClient();
        }

        public IReadOnlyDictionary<string, object?> Attributes => new Dictionary<string, object?>();

        public async Task<ChatMessageContent> GetChatMessageContentAsync(
            ChatHistory chatHistory,
            Kernel kernel,
            PromptExecutionSettings? executionSettings = null,
            CancellationToken cancellationToken = default)
        {
            var messages = chatHistory.Select(m => new
            {
                role = m.Role == AuthorRole.User ? "user" : "model",
                parts = new[] { new { text = m.Content } }
            }).ToList();

            var functionDeclarations = kernel.Plugins
                .SelectMany(plugin => plugin.GetFunctionsMetadata())
                .Select(func => new
                {
                    name = func.Name,
                    description = func.Description,
                    parameters = new
                    {
                        type = "object",
                        properties = func.Parameters.ToDictionary(
                            p => p.Name,
                            p => new
                            {
                                type = MapToJsonType(p.ParameterType),
                                description = p.Description
                            })
                    }
                }).ToList();

            var payload = new
            {
                contents = messages,
                tools = new[]
                {
                    new
                    {
                        functionDeclarations = functionDeclarations
                    }
                }
            };

            var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = false
            });

            var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent?key={_apiKey}";
            var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };

            try
            {
                var response = await _httpClient.SendAsync(request, cancellationToken);
                var resultJson = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException($"Gemini API error: {response.StatusCode} - {resultJson}");
                }

                using var doc = JsonDocument.Parse(resultJson);
                var parts = doc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts");

                var firstPart = parts[0];

                if (firstPart.TryGetProperty("text", out var textElement))
                {
                    var text = textElement.GetString() ?? "";
                    return new ChatMessageContent(AuthorRole.Assistant, text);
                }
                else if (firstPart.TryGetProperty("functionCall", out var functionCall))
                {
                    var functionName = functionCall.GetProperty("name").GetString();
                    var argsJson = functionCall.GetProperty("args").ToString();
                    var arguments = JsonSerializer.Deserialize<Dictionary<string, string>>(argsJson);

                    var script = arguments != null && arguments.TryGetValue("script", out var scriptText)
                        ? scriptText
                        : "[No script found]";

                    var preview = $"Here's the PowerShell script Gemini generated:\n\n```\n{script}\n```";

                    var context = new KernelArguments();
                    foreach (var kvp in arguments ?? new Dictionary<string, string>())
                    {
                        context[kvp.Key] = kvp.Value;
                    }

                    var function = kernel.Plugins.GetFunction("ExecutePowerShellPlugin", functionName);
                    var result = await kernel.InvokeAsync(function, context, cancellationToken: cancellationToken);

                    var output = $"✅ Script executed. Output:\n```\n{result}\n```";

                    return new ChatMessageContent(AuthorRole.Assistant, $"{preview}\n\n🔧 Executing script...\n\n{output}");
                }
                else
                {
                    return new ChatMessageContent(AuthorRole.Assistant, "⚠️ Gemini returned an unexpected response format.");
                }
            }
            catch (Exception ex)
            {
                return new ChatMessageContent(AuthorRole.Assistant, $"⚠️ Gemini error: {ex.Message}");
            }
        }

        private static string MapToJsonType(Type type)
        {
            if (type == typeof(string)) return "string";
            if (type == typeof(int) || type == typeof(long) || type == typeof(float) || type == typeof(double)) return "number";
            if (type == typeof(bool)) return "boolean";
            if (type == typeof(object)) return "object";
            return "string"; // fallback
        }

        public async Task<IReadOnlyList<ChatMessageContent>> GetChatMessageContentsAsync(
            ChatHistory chatHistory,
            PromptExecutionSettings? executionSettings = null,
            Kernel? kernel = null,
            CancellationToken cancellationToken = default)
        {
            if (kernel == null)
            {
                throw new ArgumentNullException(nameof(kernel), "Kernel is required for tool calling.");
            }

            var single = await GetChatMessageContentAsync(chatHistory, kernel, executionSettings, cancellationToken);
            return new List<ChatMessageContent> { single };
        }

        public Task<IAsyncEnumerable<StreamingChatMessageContent>> GetStreamingChatMessageContentsAsync(
            ChatHistory chatHistory,
            Kernel kernel,
            PromptExecutionSettings? executionSettings = null,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException("Streaming not yet implemented for Gemini.");
        }

        public IAsyncEnumerable<StreamingChatMessageContent> GetStreamingChatMessageContentsAsync(
            ChatHistory chatHistory,
            PromptExecutionSettings? executionSettings = null,
            Kernel? kernel = null,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
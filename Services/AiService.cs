using System.ClientModel;
using AiAssistant.Models;
using AiAssistant.Models.Enums;
using Azure;
using Azure.AI.OpenAI;
using OpenAI;
using OpenAI.Chat;

namespace AiAssistant.Services
{
    public class AiService
    {
        private readonly AppSettings _settings;

        public AiService(AppSettings settings)
        {
            _settings = settings;
        }

        public async Task<string> ProcessTextAsync(string text)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(text))
                {
                    return text;
                }

                ChatClient client = _settings.ApiProvider switch
                {
                    ApiProvider.Azure => CreateAzureClient(),
                    ApiProvider.DeepSeek => CreateDeepSeekClient(),
                    ApiProvider.OpenAI => CreateOpenAIClient(),
                    _ => throw new InvalidOperationException($"Unsupported provider: {_settings.ApiProvider}")
                };

                var messages = new List<ChatMessage>
                {
                    new SystemChatMessage(_settings.SystemChatMessage),
                    new UserChatMessage(string.Format(_settings.UserChatMessage, text)),
                };

                var response = await client.CompleteChatAsync(messages);
                return response.Value.Content[0].Text;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to process text: {ex.Message}", ex);
            }
        }

        private ChatClient CreateAzureClient()
        {
            if (
                string.IsNullOrWhiteSpace(_settings.AzureEndpoint)
                || string.IsNullOrWhiteSpace(_settings.AzureApiKey)
            )
            {
                throw new InvalidOperationException("Azure settings are not configured");
            }

            var azureClient = new AzureOpenAIClient(
                new Uri(_settings.AzureEndpoint),
                new AzureKeyCredential(_settings.AzureApiKey)
            );

            return azureClient.GetChatClient(_settings.DeploymentName);
        }

        private ChatClient CreateOpenAIClient()
        {
            if (string.IsNullOrWhiteSpace(_settings.OpenAIApiKey))
            {
                throw new InvalidOperationException("OpenAI API key is not configured");
            }

            var openAIClient = new OpenAIClient(_settings.OpenAIApiKey);
            return openAIClient.GetChatClient(_settings.Model);
        }

        private ChatClient CreateDeepSeekClient()
        {
            if (string.IsNullOrWhiteSpace(_settings.DeepSeekApiKey))
            {
                throw new InvalidOperationException("DeepSeek API key is not configured");
            }

            var endpoint = string.IsNullOrWhiteSpace(_settings.DeepSeekEndpoint)
                ? "https://api.deepseek.com"
                : _settings.DeepSeekEndpoint;

            var options = new OpenAIClientOptions
            {
                Endpoint = new Uri(endpoint)
            };

            var deepSeekClient = new OpenAIClient(
                new ApiKeyCredential(_settings.DeepSeekApiKey),
                options
            );

            return deepSeekClient.GetChatClient(_settings.DeepSeekModel);
        }
    }
}
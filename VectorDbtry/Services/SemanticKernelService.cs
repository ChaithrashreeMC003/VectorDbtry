using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

namespace RAG.Qdrant.App.Services;

public class SemanticKernelService
{
    private readonly IChatCompletionService _chat;

    public SemanticKernelService()
    {
        var builder = Kernel.CreateBuilder();

        builder.AddOpenAIChatCompletion(
            modelId: "llama3.2:3b",
            apiKey: "ollama",
            endpoint: new Uri("http://localhost:11434/v1"));

        var kernel = builder.Build();

        _chat =
            kernel.GetRequiredService<IChatCompletionService>();
    }

    public async Task<string> GenerateAsync(
        string question,
        string context)
    {
        var history = new ChatHistory();

        history.AddSystemMessage(
            """
            You are a RAG assistant.

            Answer ONLY using the supplied context.

            If the answer cannot be found in the context, say:

            I don't have enough information in the knowledge base.
            """);

        history.AddUserMessage(
            $"""
            Context:
            {context}

            Question:
            {question}
            """);

        var response =
            await _chat.GetChatMessageContentAsync(history);

        return response.Content ?? "";
    }

    public async Task<string> GenerateWithoutContextAsync(
        string question)
    {
        var history = new ChatHistory();

        history.AddSystemMessage(
            """
            You are a helpful AI assistant.

            Answer the user's question directly.
            """);

        history.AddUserMessage(question);

        var response =
            await _chat.GetChatMessageContentAsync(history);

        return response.Content ?? "";
    }
}
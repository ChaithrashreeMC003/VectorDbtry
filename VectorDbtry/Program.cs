using RAG.Qdrant.App.Data;
using RAG.Qdrant.App.Services;
using RAG.Qdrant.App.Utils;

var embedding = new OllamaEmbeddingService();
var qdrant = new QdrantService();
var llm = new SemanticKernelService();

await qdrant.CreateCollectionAsync();

Console.WriteLine("Indexing knowledge.txt...");

var text = await File.ReadAllTextAsync("Data/Knowledge.txt");

var chunks = TextChunker.Chunk(text);

ulong pointId = 1;
int i = 0;

foreach (var chunk in chunks)
{
    var vector =
        await embedding.GetEmbeddingAsync(chunk);

    await qdrant.UpsertAsync(
        pointId++,
        vector,
        chunk);

    //Console.WriteLine(
    //    $"Indexed chunk {++i}/{chunks.Count}");
}

Console.WriteLine("\nReady! Ask questions:\n");

var chatHistory = new List<ChatMessage>();

while (true)
{
    Console.Write("Q: ");

    var question = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(question))
        break;

    //
    // Store user message
    //
    chatHistory.Add(
        new ChatMessage(
            "user",
            question));

    //
    // Keep only recent messages
    //
    if (chatHistory.Count > 10)
    {
        chatHistory = chatHistory
            .TakeLast(10)
            .ToList();
    }

    //
    // Query Rewriting
    //
    string searchQuestion = question;

    if (chatHistory.Count > 1 &&
        RequiresRewrite(question))
    {
        var previousUserQuestion =
            chatHistory
                .Where(x => x.Role == "user")
                .SkipLast(1)
                .LastOrDefault();

        if (previousUserQuestion is not null)
        {
            searchQuestion =
                $"{question} regarding {previousUserQuestion.Content}";
        }
    }

    //Console.WriteLine(
    //    $"\nSearch Question: {searchQuestion}");

    //
    // Create embedding
    //
    var queryVector =
        await embedding.GetEmbeddingAsync(
            searchQuestion);

    //
    // Search Qdrant
    //
    var results =
        await qdrant.SearchAsync(
            queryVector,
            3);

    if (!results.Any())
    {
        Console.WriteLine(
            "\nNo matching chunks found.");

        continue;
    }

    //
    // Similarity Score
    //
    var bestScore =
        results.Max(x => x.Score);

    Console.WriteLine(
        $"Best similarity score: {bestScore:F3}");

    //
    // Debug Chunks
    //
    //Console.WriteLine(
    //    "\nRetrieved Chunks:");

    //foreach (var result in results)
    //{
    //    Console.WriteLine(
    //        $"Score: {result.Score:F3}");

    //    Console.WriteLine(
    //        result.Text);

    //    Console.WriteLine(
    //        "--------------------------");
    //}

    //
    // Confidence Threshold
    //
    if (bestScore < 0.55f)
    {
        var fallbackAnswer =
       await llm.GenerateWithoutContextAsync(question);

        Console.WriteLine(
            $"\nA: {fallbackAnswer}\n");

        chatHistory.Add(
            new ChatMessage(
                "assistant",
                fallbackAnswer));


        continue;
    }

    //
    // Build Context
    //
    var context =
        string.Join(
            "\n---\n",
            results.Select(x => x.Text));

    //
    // Generate Answer
    //
    var answer =
        await llm.GenerateAsync(
            question,
            context);

    Console.WriteLine(
        $"\nA: {answer}\n");

    //
    // Store assistant response
    //
    chatHistory.Add(
        new ChatMessage(
            "assistant",
            answer));
}

static bool RequiresRewrite(string question)
{
    string[] indicators =
    {
        "it",
        "they",
        "them",
        "that",
        "this",
        "above",
        "those",
        "these",
        "some more",
        "tell me more",
        "more information",
        "explain further",
        "elaborate"
    };

    return indicators.Any(x =>
        question.Contains(
            x,
            StringComparison.OrdinalIgnoreCase));
}
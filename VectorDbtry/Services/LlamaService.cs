using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace RAG.Qdrant.App.Services
{
    public class LlamaService
    {
        private readonly HttpClient _http = new();

        public async Task<string> GenerateAsync(string question, string context)
        {
            var prompt = $"""
You are a helpful assistant.

Answer the question using the supplied context.

If the answer is present in the context,
provide the answer clearly and completely.

Only respond with:
I don't have enough information in the knowledge base.

when the answer truly cannot be found in the context.

Context:
{context}

Question:
{question}
""";

            var response = await _http.PostAsJsonAsync(
                "http://localhost:11434/api/generate",
                new
                {
                    model = "llama3.2:3b",
                    prompt,
                    stream = false
                });

            var result = await response.Content
                .ReadFromJsonAsync<LlamaResponse>();

            return result!.response;
        }

        private class LlamaResponse
        {
            public string response { get; set; } = "";
        }

        public async Task<string> GenerateWithoutContext(string question)
        {
            var response = await _http.PostAsJsonAsync(
                "http://localhost:11434/api/generate",
                new
                {
                    model = "llama3.2:3b",
                    prompt = question,
                    stream = false
                });

            var result = await response.Content
                .ReadFromJsonAsync<LlamaResponse>();

            return result!.response;
        }
    }
}

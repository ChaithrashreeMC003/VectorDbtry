using RAG.Qdrant.App.Data;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace RAG.Qdrant.App.Services
{
    public class QueryRewriteService
    {

        private readonly HttpClient _http = new();

        public async Task<string> RewriteAsync(
            string question,
            IEnumerable<ChatMessage> history)
        {
            var historyText =
                string.Join(
                    "\n",
                    history.Select(x =>
                        $"{x.Role}: {x.Content}"));

            var prompt = $"""
You are a query rewriting assistant.

Your task is ONLY to resolve references using conversation history.

Rules:
- If the question is already standalone, return it unchanged.
- Do not improve the question.
- Do not summarize.
- Do not expand the question.
- Do not change user intent.
- Resolve references like:
  - it
  - they
  - above
  - this
  - that
- Return ONLY the rewritten question.

Conversation:
{historyText}

Question:
{question}

Standalone Question:
""";

            var response =
                await _http.PostAsJsonAsync(
                    "http://localhost:11434/api/generate",
                    new
                    {
                        model = "llama3.2:3b",
                        prompt,
                        stream = false
                    });

            var result =
                await response.Content
                    .ReadFromJsonAsync<LlamaResponse>();

            return result!.response.Trim();
        }

        private class LlamaResponse
        {
            public string response { get; set; } = "";
        }

    }

}

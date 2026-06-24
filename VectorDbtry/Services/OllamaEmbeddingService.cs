using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace RAG.Qdrant.App.Services
{
    public class OllamaEmbeddingService
    {
        private readonly HttpClient _http = new();

        public async Task<float[]> GetEmbeddingAsync(string text)
        {
            var response = await _http.PostAsJsonAsync(
                "http://localhost:11434/api/embeddings",
                new
                {
                    model = "nomic-embed-text",
                    prompt = text
                });

            var result = await response.Content
                .ReadFromJsonAsync<OllamaEmbeddingResponse>();

            return result!.embedding;
        }

        private class OllamaEmbeddingResponse
        {
            public float[] embedding { get; set; } = [];
        }
    }
}

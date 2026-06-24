using Qdrant.Client;
using Qdrant.Client.Grpc;
using RAG.Qdrant.App.Data;

namespace RAG.Qdrant.App.Services
{
    public class QdrantService
    {
        private readonly QdrantClient _client = new("localhost", 6334);
        private const string Collection = "notes";

        public async Task CreateCollectionAsync()
        {
            var collections = await _client.ListCollectionsAsync();

            if (!collections.Contains(Collection))
            {
                await _client.CreateCollectionAsync(
                    Collection,
                    new VectorParams
                    {
                        Size = 768,
                        Distance = Distance.Cosine
                    });
            }
        }

        public async Task UpsertAsync(ulong id, float[] vector, string text)
        {
            await _client.UpsertAsync(
                Collection,
                new List<PointStruct>
                {
                    new PointStruct
                    {
                        Id = id,
                        Vectors = vector,
                        Payload =
                        {
                            ["text"] = text
                        }
                    }
                });
        }

        public async Task<List<SearchResult>> SearchAsync(
    float[] queryVector,
    int topK = 3)
        {
            var results = await _client.SearchAsync(
                Collection,
                queryVector,
                limit: (ulong)topK);

            return results
                .Select(r => new SearchResult
                {
                    Text = r.Payload["text"].StringValue,
                    Score = r.Score
                })
                .ToList();
        }
    }
}
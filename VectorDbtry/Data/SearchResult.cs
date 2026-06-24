namespace RAG.Qdrant.App.Data
{
    public class SearchResult
    {
        public string Text { get; set; } = string.Empty;

        public float Score { get; set; }
    }
}

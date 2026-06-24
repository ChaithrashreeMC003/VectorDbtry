using System;
using System.Collections.Generic;
using System.Text;

namespace RAG.Qdrant.App.Utils
{
    public static class TextChunker
    {
        public static List<string> Chunk(
            string text,
            int chunkSize = 100,
            int overlap = 20)
        {
            var words = text.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries);

            var chunks = new List<string>();

            for (int i = 0; i < words.Length; i += chunkSize - overlap)
            {
                var chunkWords = words
                    .Skip(i)
                    .Take(chunkSize)
                    .ToArray();

                chunks.Add(string.Join(" ", chunkWords));

                if (i + chunkSize >= words.Length)
                    break;
            }

            return chunks;
        }
    }
}

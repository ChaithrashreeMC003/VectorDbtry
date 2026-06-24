# VectorDbtry - Local RAG Application with .NET, Qdrant, Ollama, and Semantic Kernel

A lightweight Retrieval-Augmented Generation (RAG) application built with .NET that demonstrates how to combine local Large Language Models (LLMs), vector databases, embeddings, and Semantic Kernel to answer questions from a custom knowledge base.

The application indexes a local text file, stores embeddings in Qdrant, retrieves relevant content using vector similarity search, and generates answers using a local Llama model running through Ollama.

---

# Features

* Local-first RAG implementation
* Vector storage using Qdrant
* Embedding generation using Ollama
* Answer generation using Llama 3.2
* Semantic Kernel integration
* Automatic text chunking
* Similarity-based retrieval
* Context-aware follow-up questions
* No cloud dependencies
* Fully runnable on a developer machine

---

# Technology Stack

| Component       | Technology                |
| --------------- | ------------------------- |
| Runtime         | .NET 10                   |
| Vector Database | Qdrant                    |
| Embedding Model | nomic-embed-text          |
| Chat Model      | llama3.2:3b               |
| AI Framework    | Microsoft Semantic Kernel |
| LLM Host        | Ollama                    |
| Storage         | Local Text File           |

---

# Solution Architecture

```text
                        ┌────────────────────┐
                        │  Knowledge.txt     │
                        └─────────┬──────────┘
                                  │
                                  ▼
                       ┌─────────────────────┐
                       │    Text Chunker     │
                       └─────────┬───────────┘
                                 │
                                 ▼
                    ┌──────────────────────────┐
                    │ Ollama Embedding Service │
                    │ nomic-embed-text         │
                    └─────────┬────────────────┘
                              │
                              ▼
                    ┌──────────────────────────┐
                    │       Qdrant DB          │
                    │ Vector Storage           │
                    └─────────┬────────────────┘
                              │
                              ▼
                        User Question
                              │
                              ▼
                    Generate Question Embedding
                              │
                              ▼
                    Vector Similarity Search
                              │
                              ▼
                 Retrieve Relevant Knowledge
                              │
                              ▼
                    Semantic Kernel + Llama
                              │
                              ▼
                        Final Answer
```

---

# Project Structure

```text
VectorDbtry/
│
├── Program.cs
│
├── Data/
│   ├── Knowledge.txt
│   ├── ChatMessage.cs
│   └── SearchResult.cs
│
├── Services/
│   ├── OllamaEmbeddingService.cs
│   ├── QdrantService.cs
│   ├── SemanticKernelService.cs
│   ├── LlamaService.cs
│   └── QueryRewriteService.cs
│
├── Utils/
│   └── TextChunker.cs
│
└── RAG.Qdrant.App.csproj
```

---

# How It Works

## 1. Knowledge Loading

The application reads content from:

```text
Data/Knowledge.txt
```

This file acts as the knowledge base for the RAG system.

---

## 2. Text Chunking

Large documents are split into smaller overlapping chunks.

Current configuration:

```text
Chunk Size   : 100 words
Overlap      : 20 words
```

This improves retrieval quality by preserving context across chunks.

---

## 3. Embedding Generation

Each chunk is converted into a vector embedding using:

```text
nomic-embed-text
```

via the Ollama Embeddings API.

Example:

```http
POST /api/embeddings
```

---

## 4. Vector Storage

Generated embeddings are stored inside a Qdrant collection.

Configuration:

```text
Collection Name : notes
Distance Metric : Cosine Similarity
Vector Size     : 768
```

---

## 5. User Question Processing

When a user asks a question:

```text
Q: What is Retrieval Augmented Generation?
```

The question is converted into an embedding using the same embedding model.

---

## 6. Similarity Search

Qdrant searches for the most relevant chunks.

Current configuration:

```text
Top Results Returned : 3
Similarity Threshold : 0.55
```

---

## 7. Context Retrieval

If matching content exists:

```text
Knowledge Chunks
+
User Question
```

are sent to the LLM.

Otherwise, the LLM answers directly without retrieved context.

---

## 8. Answer Generation

Semantic Kernel sends the prompt to:

```text
llama3.2:3b
```

running locally in Ollama.

The generated answer is displayed in the console.

---

# Prerequisites

Install the following:

## 1. .NET SDK

Download:

https://dotnet.microsoft.com/download

Verify installation:

```bash
dotnet --version
```

---

## 2. Ollama

Download:

https://ollama.com

Verify:

```bash
ollama --version
```

---

## 3. Pull Required Models

```bash
ollama pull nomic-embed-text

ollama pull llama3.2:3b
```

---

## 4. Docker

Install Docker Desktop:

https://www.docker.com/products/docker-desktop

---

## 5. Start Qdrant

```bash
docker run -d \
-p 6333:6333 \
-p 6334:6334 \
--name qdrant \
qdrant/qdrant
```

Verify:

```text
http://localhost:6333/dashboard
```

---

# Running the Application

Navigate to the project directory:

```bash
cd VectorDbtry
```

Build:

```bash
dotnet build
```

Run:

```bash
dotnet run
```

---

# Sample Execution

```text
Indexing knowledge.txt...

Collection ready.

Generating embeddings...

Knowledge indexed.

Ready! Ask questions:

Q: What is RAG?

Best similarity score: 0.812

A: Retrieval Augmented Generation (RAG) is a technique that combines
information retrieval with large language models...
```

---

# Configuration

Current values are hardcoded.

| Setting              | Value            |
| -------------------- | ---------------- |
| Qdrant Host          | localhost        |
| Qdrant Port          | 6334             |
| Collection           | notes            |
| Vector Size          | 768              |
| Embedding Model      | nomic-embed-text |
| Chat Model           | llama3.2:3b      |
| Similarity Threshold | 0.55             |
| Top Results          | 3                |

---

# Conversation Memory

The application stores the last 10 chat messages.

Simple follow-up detection is implemented for prompts such as:

```text
Tell me more
Explain that
What about it?
Can you elaborate?
```

The previous user question is appended to provide additional context.

---

# Updating the Knowledge Base

Modify:

```text
Data/Knowledge.txt
```

Example:

```text
RAG stands for Retrieval Augmented Generation.

Qdrant is a vector database used for semantic search.

Semantic Kernel is Microsoft's orchestration framework for AI applications.
```

Restart the application to re-index the updated content.

---

# Troubleshooting

## Qdrant Connection Errors

Ensure Qdrant is running:

```bash
docker ps
```

Verify ports:

```text
6333
6334
```

---

## Ollama Not Running

Start Ollama:

```bash
ollama serve
```

Verify:

```text
http://localhost:11434
```

---

## Missing Models

Install required models:

```bash
ollama pull nomic-embed-text

ollama pull llama3.2:3b
```

---

## Knowledge File Not Found

Run the application from the project directory:

```bash
cd VectorDbtry

dotnet run
```

---

# Future Enhancements

* PDF document ingestion
* Word document ingestion
* Multiple knowledge sources
* Metadata filtering
* Hybrid search (Vector + Keyword)
* Query rewriting using LLM
* Persistent chat history
* ASP.NET Core Web API
* Blazor or React UI
* Streaming responses
* Agent-based workflows with Semantic Kernel
* Docker Compose deployment

---

# Learning Objectives

This project demonstrates:

* Retrieval Augmented Generation (RAG)
* Vector Databases
* Embedding Models
* Semantic Search
* Ollama Integration
* Semantic Kernel Integration
* Context Injection
* Local LLM Workflows
* AI Application Architecture

It serves as an excellent starting point for building production-grade AI assistants, document chat systems, internal knowledge bots, and enterprise search applications.

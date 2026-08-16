# AI RAG Enterprise Decision Assistant

An enterprise-oriented **Retrieval-Augmented Generation (RAG)** application built using **.NET 10, Clean Architecture, Ollama, and Qdrant Cloud**.

Purpose
This project demonstrates a practical enterprise RAG architecture using .NET, local LLM inference, embeddings, semantic vector search, and Qdrant Cloud.

## 🚀 Technologies

- .NET 10 / ASP.NET Core Web API
- C#
- Clean Architecture
- Ollama
- Llama 3.1
- nomic-embed-text
- Qdrant Cloud
- PdfPig
- MediatR
- xUnit
- Swagger

## 🏗️ Architecture

```text
PDF Document
    ↓
Text Extraction
    ↓
Chunking
    ↓
Embeddings (Ollama)
    ↓
Qdrant Cloud
    ↓
User Question
    ↓
Semantic Search
    ↓
Relevant Chunks
    ↓
Llama 3.1
    ↓
Grounded Answer + Sources


## Architecture Overview
The application follows a Clean Architecture approach with clear separation between Domain, Application, Infrastructure, and API layers.

```text
                    ┌─────────────────────────────┐
                    │          Client             │
                    │      Swagger / REST API     │
                    └──────────────┬──────────────┘
                                   │
                                   ▼
                    ┌─────────────────────────────┐
                    │        API Layer             │
                    │ ASP.NET Core Web API        │
                    └──────────────┬──────────────┘
                                   │
                                   ▼
                    ┌─────────────────────────────┐
                    │     Application Layer        │
                    │                             │
                    │ DocumentService             │
                    │ RagService                  │
                    │ IRagService                 │
                    └──────────────┬──────────────┘
                                   │
                    ┌──────────────┼──────────────┐
                    │              │              │
                    ▼              ▼              ▼
             Embedding        Vector Store     Chat Service
               Service          Service          Service
                    │              │              │
                    ▼              ▼              ▼
             Ollama          Qdrant Cloud       Ollama
          nomic-embed-text                    llama3.1



## 📂 Project Structure

```text
AIRagEnterpriseDecisionAssistant
│
├── AIRagEnterpriseDecisionAssistant.Api
│   ├── Controllers
│   ├── Middleware
│   ├── Program.cs
│   └── appsettings.json
│
├── AIRagEnterpriseDecisionAssistant.Application
│   ├── DTOs
│   ├── Interfaces
│   ├── Services
│   └── Prompts
│
├── AIRagEnterpriseDecisionAssistant.Domain
│   ├── Entities
│   └── Interfaces
│
├── AIRagEnterpriseDecisionAssistant.Infrastructure
│   ├── AI
│   │   ├── Models
│   │   └── Ollama
│   ├── Documents
│   ├── Persistence
│   ├── VectorStore
│   └── DependencyInjection
│
├── AIRagEnterpriseDecisionAssistant.Tests
│   └── Application
│       └── Services
│
├── AIRagEnterpriseDecisionAssistant.sln
├── .gitignore
└── README.md


🔌 APIs
Upload Document
POST /api/Documents/upload

Uploads a PDF, extracts its content, creates chunks, generates embeddings, and indexes them in Qdrant Cloud.

Ask Question
POST /api/Rag/ask

Example:

{
  "question": "How did resource utilization change between 2022 and 2025?",
  "topK": 5
}

The API returns a grounded answer along with the relevant document sources.

🤖 AI Configuration

Ollama is used locally with:

llama3.1
nomic-embed-text

Qdrant Cloud is used as the vector database.

Qdrant Cloud Host, API Key and other sensitive configuration are stored using .NET User Secrets and are not committed to GitHub.

Example:
dotnet user-secrets list --project "AIRagEnterpriseDecisionAssistant.Api\AIRagEnterpriseDecisionAssistant.Api.csproj"

🧪 Test Scenarios

The project currently covers three RAG scenarios:

Company Performance – Analyze performance between 2022 and 2025.
Resource Utilization – Compare utilization between 2022 and 2025.
Unsupported Question – Verify that the system does not hallucinate information unavailable in the documents.
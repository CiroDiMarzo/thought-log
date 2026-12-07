# thought-log

Personal attention-tracking platform: capture your thoughts and distractions with low-friction voice input, then let an AI pipeline transcribe, categorize (category, context, trigger) and aggregate them into a timeline that shows where your attention actually goes.

## Features

- Low-friction capture of thoughts/distractions (text now, voice input coming)
- AI pipeline: transcription + extraction of category, sub-category and duration (mock extractors today, AI implementations tomorrow)
- Domain model with state machine (`New` → `Saved` → `Processed`)
- REST API with automatic request validation (data annotations, .NET 10 minimal APIs)
- Unit tests (xUnit) for the domain rules

## Tech stack

- .NET 10 (ASP.NET Core minimal APIs)
- xUnit for testing
- Planned: Azure (API + SQL + Blob Storage + messaging), CI/CD, Kibana logging, responsive ASP.NET UI, SPFx web part

## Project structure

```
Capstone.ThoughtsLog.Controllers/    ← API (endpoints, DTO contracts)
Capstone.ThoughtsLog.Domain/         ← entities, enums, service interfaces (no dependencies)
Capstone.ThoughtsLog.Infrastructure/ ← mock/AI extractors and other adapters
Capstone.ThoughtsLog.Domain.Tests/   ← xUnit tests
```

## Getting started

```bash
dotnet restore
dotnet run --project Capstone.ThoughtsLog.Controllers
```

Then send a capture (or use the `.http` file with the REST Client extension):

```http
POST {{HostAddress}}/capture
Content-Type: application/json

{
  "text": "I got distracted by social media for 20 minutes"
}
```

## Running tests

```bash
dotnet test
```

## Roadmap

- [ ] Voice input (audio stream → blob storage)
- [ ] AI-based extractors replacing the mocks
- [ ] SQL persistence
- [ ] Async pipeline via messaging
- [ ] Timeline & aggregations UI
- [ ] Azure deployment + CI/CD

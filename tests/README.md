# Tests

A small, dependency-free test runner for the pure parts of the engine: the knowledge gate, the
sentence limiter, LLM JSON parsing, reply-length rules and the world-data validator. No test
framework or NuGet packages; each test is a named check, and the exit code is the number of
failures.

```powershell
dotnet run --project tests/NPCRAGSystem.Tests
```

These don't call Ollama. Model behaviour is checked separately with scripted `--dev` runs
(see `docs/review/`).

# CodeAct — sandboxed Python with Hyperlight + Microsoft Agent Framework

> ▶️ **Watch the video (PT-BR):** [CodeAct no Microsoft Agent Framework: 175 mil tokens contra 4,7 mil](https://www.youtube.com/watch?v=nCHFB3AGrq4&list=PLagWy4RVE5D-zG5tHWz5f_Vt8Mp6p1F--) · Part of the [Microsoft Agent Framework series](https://github.com/carlosmachel/maf-azurebrasil-hub) on AzureBrasil.Cloud, with code for every episode.

Demo from an AzureBrasil.Cloud live session. Instead of exposing many small tools, the agent gets **one** capability: write Python and run it in a **Hyperlight micro-VM sandbox** (`execute_code`). This is the *CodeAct* pattern — the model solves quantitative questions with code instead of guessing.

## What it shows

- `HyperlightCodeActProvider` added as an `AIContextProvider`
- Python guest compiled to WASM/AOT (`python-sandbox.aot`), resolved per platform from the NuGet `runtimes` folder
- OpenTelemetry on the agent (`.UseOpenTelemetry()`): one `gen_ai.*` span per run and child spans for each `execute_code` call, exported to the console

```
"What is the 20th Fibonacci number?"
  → model writes Python → execute_code (sandbox) → 6765
```

## Stack

.NET 10 · `Microsoft.Agents.AI` · `Microsoft.Agents.AI.Hyperlight` (preview) · Hyperlight sandbox · OpenTelemetry · Azure OpenAI

## Requirements

- Linux x64 or Windows x64 with hardware virtualization (Hyperlight uses KVM / Windows Hypervisor Platform). macOS is not supported.
- Azure OpenAI deployment and `az login`

## Run

```bash
cd src/CodeAct
cat > .env <<'ENV'
AZURE_OPENAI_ENDPOINT=https://<your-resource>.openai.azure.com/
AZURE_OPENAI_DEPLOYMENT_NAME=gpt-5.4-mini
ENV
dotnet run
```

> `EnableSensitiveData = true` prints prompts and code in the traces. Keep it off outside demos.

// Copyright (c) Microsoft. All rights reserved.

// This sample shows how to use HyperlightCodeActProvider as a sandboxed Python
// code interpreter: the model can write and execute arbitrary Python code to
// answer quantitative questions without calling any additional tools.

using Azure.AI.OpenAI;
using Azure.Identity;
using dotenv.net;
using System.Runtime.InteropServices;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hyperlight;
using OpenAI.Chat;
using OpenTelemetry;
using OpenTelemetry.Trace;

DotEnv.Load();

// Build OTel TracerProvider — listens on the "CodeAct" source emitted by
// OpenTelemetryAgent and writes every agent span to the console.
// 'using var' ensures it is flushed/disposed when the program exits.
using var tracerProvider = Sdk.CreateTracerProviderBuilder()
    .AddSource("CodeAct")
    .SetSampler(new AlwaysOnSampler())
    .AddConsoleExporter()
    .Build();

var endpoint = Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT") ?? throw new InvalidOperationException("AZURE_OPENAI_ENDPOINT is not set.");
var deploymentName = Environment.GetEnvironmentVariable("AZURE_OPENAI_DEPLOYMENT_NAME") ?? "gpt-5.4-mini";

// Resolve the platform-specific .aot guest module from the runtimes folder
// where NuGet places it. Falls back to AppContext.BaseDirectory for custom paths.
string assemblyFolder = AppContext.BaseDirectory;
string rid = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "win-x64" : "linux-x64";
string wasmPath = Path.Combine(assemblyFolder, "runtimes", rid, "native", "python-sandbox.aot");

// Define a variável de ambiente dinamicamente antes de iniciar o Sandbox
Environment.SetEnvironmentVariable("HYPERLIGHT_PYTHON_GUEST_PATH", wasmPath);

using var codeAct = new HyperlightCodeActProvider(
    HyperlightCodeActProviderOptions.CreateForWasm(wasmPath));

// Create the base agent, then wrap it with the Agents.AI OpenTelemetry decorator.
// .UseOpenTelemetry() emits gen_ai.* spans for every RunAsync call, including
// child spans for each execute_code tool invocation.
AIAgent agent = new AzureOpenAIClient(
        new Uri(endpoint),
        new DefaultAzureCredential())
    .GetChatClient(deploymentName)
    .AsAIAgent(new ChatClientAgentOptions()
    {
        ChatOptions = new() { Instructions = "You are a helpful assistant. When the user asks something quantitative, write Python and call `execute_code` instead of guessing." },
        AIContextProviders = [codeAct],
    })
    .AsBuilder()
    .UseOpenTelemetry(sourceName: "CodeAct", configure: a => a.EnableSensitiveData = true)
    .Build();

Console.WriteLine(await agent.RunAsync("What is the 20th Fibonacci number?"));
Console.WriteLine(await agent.RunAsync("Compute the mean and standard deviation of [1, 4, 9, 16, 25, 36]."));
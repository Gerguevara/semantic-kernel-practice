using Microsoft.Extensions.Configuration;
using Microsoft.SemanticKernel;

// Build configuration for a console app, including user-secrets.
var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddUserSecrets<Program>(optional: true)
    .AddEnvironmentVariables()
    .Build();

var deploymentName = configuration["AzureOpenAI:DeploymentName"];
var endpoint = configuration["AzureOpenAI:Endpoint"];
var apiKey = configuration["AzureOpenAI:ApiKey"];

if (string.IsNullOrWhiteSpace(deploymentName) ||
    string.IsNullOrWhiteSpace(endpoint) ||
    string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine("Faltan valores de configuración de Azure OpenAI.");
    return;
}


// Create the kernel with Azure OpenAI Chat Completion service
var kernelBuilder = Kernel.CreateBuilder();
kernelBuilder.AddAzureOpenAIChatCompletion(deploymentName, endpoint, apiKey);

var kernel = kernelBuilder.Build();

Console.WriteLine("Kernel with Azure OpenAI Chat Completion service has been created.");
Console.WriteLine("How can I assist you today?");

var prompt = Console.ReadLine();

if (string.IsNullOrWhiteSpace(prompt))
{
    Console.WriteLine("Prompt vacío. Intenta de nuevo.");
    return;
}

Console.WriteLine("Response from Azure OpenAI Chat Completion (streaming):");

// no streaming response
//var response = await kernel.InvokePromptAsync(prompt);

// Invoke the prompt with streaming response
await foreach (var chunk in kernel.InvokePromptStreamingAsync(prompt))
{
    Console.Write(chunk);
}

Console.WriteLine();

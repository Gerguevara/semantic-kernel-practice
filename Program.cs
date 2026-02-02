using Microsoft.Extensions.Configuration;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Plugins.Core;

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

// Añadimos el plugin con un nombre explícito
kernelBuilder.Plugins.AddFromType<ConversationSummaryPlugin>("ConversationSummaryPlugin");

var kernel = kernelBuilder.Build();

Console.WriteLine("What to you want to summarize?");
var input = Console.ReadLine() ?? string.Empty;

// Usamos KernelArguments para pasar el input
var arguments = new KernelArguments { ["input"] = input };
var summaryPlugin = kernel.Plugins["ConversationSummaryPlugin"];
// Invocación usando el nombre que definimos arriba
var summaryTask = kernel.InvokeAsync(summaryPlugin["SummarizeConversation"], arguments);
var topicsTask = kernel.InvokeAsync(summaryPlugin["GetConversationTopics"], arguments);
var actionItemsTask = kernel.InvokeAsync(summaryPlugin["GetConversationActionItems"], arguments);

var results = await Task.WhenAll(summaryTask, topicsTask, actionItemsTask);

// Extraemos el valor de FunctionResult
var summary = results[0].GetValue<string>();
var topics = results[1].GetValue<string>();
var actionItems = results[2].GetValue<string>();

Console.WriteLine("===============================");
Console.WriteLine("Summary:");
Console.WriteLine(summary);
Console.WriteLine("===============================");
Console.WriteLine("Topics:");
Console.WriteLine(topics);
Console.WriteLine("===============================");
Console.WriteLine("Action items:");
Console.WriteLine(actionItems);

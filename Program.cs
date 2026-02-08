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
    Console.WriteLine("Missing Azure OpenAI configuration. Please check your settings.");
    return;
}


// Create the kernel with Azure OpenAI Chat Completion service
var kernelBuilder = Kernel.CreateBuilder();
kernelBuilder.AddAzureOpenAIChatCompletion(deploymentName, endpoint, apiKey);

var kernel = kernelBuilder.Build();
// Create the plugin from the prompt directory
var plugin = kernel.CreatePluginFromPromptDirectory("Plugins/CarrearCoach");

Console.WriteLine("Tell me about your career role:");
var careerRole = Console.ReadLine() ?? string.Empty;

// Invoke the plugin
var arguments = new KernelArguments { ["careerFocus"] = careerRole };
var result = await kernel.InvokeAsync(plugin["Prompts"], arguments);
Console.WriteLine(result);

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

Console.WriteLine("Tell me about your career goals:");
var careerHistory = Console.ReadLine() ?? string.Empty;

string prompt = @"This is some information about the user's background:
{{$careerHistory}}

Given this user's background, provide a list of relevant career choices.";

var result = await kernel.InvokePromptAsync(
    prompt,
    new(){{ "careerHistory" , careerHistory} }
);

var output = result.GetValue<string>() ?? string.Empty;
Console.WriteLine("Career Advice:");
Console.WriteLine(output);

using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.SemanticKernel;

namespace MeetingNotesSumarizerConsole.Services;

public class SemanticKernelService
{
  private readonly Kernel _kernel;

  public SemanticKernelService(IConfiguration config)
  {
    var azureOpenAIConfig = config.GetSection("AzureOpenAI");
    var endpoint = azureOpenAIConfig["Endpoint"];
    var apiKey = azureOpenAIConfig["ApiKey"];
    var deploymentName = azureOpenAIConfig["DeploymentName"];

    if (string.IsNullOrEmpty(endpoint) || string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(deploymentName))
    {
      throw new ArgumentException("Azure OpenAI configuration is missing or incomplete.");
    }

    var builder = Kernel.CreateBuilder();
    builder.AddAzureOpenAIChatCompletion(deploymentName, endpoint, apiKey);
    _kernel = builder.Build();
  }

  public async Task<KernelFunction> LoadPrompt(string filePath, string functionName)
  {
    var promptText = await File.ReadAllTextAsync(filePath);

    var templateConfig = new PromptTemplateConfig()
    {
      Template = promptText,
      Name = functionName,
    };

    return _kernel.CreateFunctionFromPrompt(templateConfig);
  }

  public Task<FunctionResult> RunAsync(KernelFunction function, string input)
  {
    var args = new KernelArguments { ["input"] = input };
    return _kernel.InvokeAsync(function, args);
  }
}

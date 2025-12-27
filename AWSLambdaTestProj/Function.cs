using Amazon.Lambda.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using AWSLambdaTestProj.Models;
using AWSLambdaTestProj.Services;
using System.Text.Json;
// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace AWSLambdaTestProj;

public class Function
{

    private readonly ILogger<Function> _logger;
    private readonly IServiceProvider _serviceProvider;
    
    public Function() : this(Startup.CreateServiceProvider())
    {

    }

    public Function(IServiceProvider serviceProvider, ILogger<Function>? logger = null)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        _logger = logger ?? _serviceProvider.GetService<ILogger<Function>>()!; 
    }
    
    /// <summary>
    /// A simple function that takes a string and does a ToUpper
    /// </summary>
    /// <param name="input"></param>
    /// <param name="context"></param>
    /// <returns></returns>
    public async Task<List<PricingTask>> FunctionHandler(JsonElement input, ILambdaContext context)
    {
        _logger.LogInformation($"Starting Pricing Request Builder Process...");
        var service = _serviceProvider.GetRequiredService<IPricingRequestBuilderService>();
        _logger.LogInformation("Executing request");
        var pricingTask = await service.BuildPricingTaskAsync();
        _logger.LogInformation("Ending Pricing Request Builder Process...");
        return pricingTask;
        return input.ToUpper();
    }
}

using Xunit;
using Amazon.Lambda.Core;
using Amazon.Lambda.TestUtilities;
using Moq;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using AWSLambdaTestProj.Models;
using AWSLambdaTestProj.Services;
using FluentAssertions;

namespace AWSLambdaTestProj.Tests;

public class FunctionTest
{
    [Fact]
    public void TestToUpperFunction()
    {

        // Invoke the lambda function and confirm the string was upper cased.
        var context = new TestLambdaContext();
        var jsonInput = new JsonElement();
        var ServiceProvider = new Mock<IServiceProvider>();
        var mockLogger = new Mock<ILogger<Function>>();
        var mockPricingService = new Mock<IPricingRequestBuilderService>();
        var sut = new Function(ServiceProvider.Object, mockLogger.Object);
        List<PricingTask> Expected;

        var pricingBatch = Expected = MockData.GenerateBatches();
        ServiceProvider.Setup(c => c.GetService(typeof(IPricingRequestBuilderService))).Returns(mockPricingService.Object);
        mockPricingService.Setup(x => x.BuildPricingTaskAsync()).Returns(Task.FromResult(pricingBatch));

        //Act
        var result = sut.FunctionHandler(jsonInput, context).Result;
        //Assert
        result.Should().BeEquivalentTo(Expected);

    }
}

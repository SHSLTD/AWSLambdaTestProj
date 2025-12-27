using AWSLambdaTestProj.Models;

namespace AWSLambdaTestProj.Services
{
    public interface IPricingRequestBuilderService
    {
        Task<List<PricingTask>> BuildPricingTaskAsync();
    }
}
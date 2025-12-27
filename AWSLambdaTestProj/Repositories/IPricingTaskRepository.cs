using AWSLambdaTestProj.Models;

namespace AWSLambdaTestProj.Repositories
{
    public interface IPricingTaskRepository
    {
        Task<PricingInstrument> GetPricingInstruments();
        Task SaveBatchAsync(List<PricingTask> pricingTasks);
    }
}
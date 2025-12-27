using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using AWSLambdaTestProj.Configs;
using AWSLambdaTestProj.Helpers;
using AWSLambdaTestProj.Models;
using AWSLambdaTestProj.Repositories;

namespace AWSLambdaTestProj.Services
{
    public class PricingRequestBuilderService : IPricingRequestBuilderService
    {
        public readonly AppSettings _appSettings;
        private readonly IPricingTaskRepository _pricingTaskRepository;
        private readonly ILogger<IPricingRequestBuilderService> _logger;

        public PricingRequestBuilderService(IOptions<AppSettings> appSettings, IPricingTaskRepository pricingRepository, ILogger<IPricingRequestBuilderService> logger)
        {
            _appSettings = appSettings.Value;
            _pricingTaskRepository = pricingRepository;
            _logger = logger;
        }

        public async Task<List<PricingTask>> BuildPricingTaskAsync()
        {
            try
            {
                using (_logger.BeginScope("Processing pricing input"))
                {
                    _logger.LogInformation("Get pricing Instruments");
                    var instruments = await GetInstruments();

                    var batches = await GenerateBatches(instruments);

                    await _pricingTaskRepository.SaveBatchAsync(batches);
                    _logger.LogInformation("Processing complete");

                    return batches;
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError("Error occured when processing the builder. Error : (Error)", ex.Message);
                throw;
            }
        }

        private async Task<List<PricingTask>> GenerateBatches(PricingInstrument pricingInstruments)
        {
            var batchSize = _appSettings.InstrumentSize;
            var skip = 0;
            var taskId = 0;
            var jobId = Guid.NewGuid().ToString();
            var universe = pricingInstruments.Universe;
            var pricingTaskList = new List<PricingTask>();

            while (universe?.Count > skip)
            {
                var pricingTask = new PricingTask
                {
                    jobId = jobId,
                    TaskId = "task-" + (taskId + 1).ToString("D2"),
                    PayloadLocation = new PayloadLocation(Bucket = "sample-bucket", Key = "item-key"),
                    Data = universe.Skip(skip).Take(batchSize).ToList(),
                    TaskState = TaskStates.Pending.ToString()
                };

                skip += batchSize;
                taskId++;
                pricingTaskList.Add(pricingTask);

            }
            return await Task.FromResult(pricingTaskList);
        }

        private async Task<PricingInstrument> GetInstruments()
        {
            return await _pricingTaskRepository.GetPricingInstruments();
        }
    }
}

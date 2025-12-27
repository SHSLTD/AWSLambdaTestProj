using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Amazon.DynamoDBv2.DataModel;
using Microsoft.Extensions.Options;
using AWSLambdaTestProj.Configs;
using AWSLambdaTestProj.Models;

namespace AWSLambdaTestProj.Repositories
{
    public class PricingTaskRepository : IPricingTaskRepository
    {
        private readonly DBConfig _dbConfig;
        private readonly IDynamoDBContext _dynamoDBContext;

        public PricingTaskRepository(IDynamoDBContext dynamoDBContext, IOptions<DBConfig> dbConfig)
        {
            _dynamoDBContext = dynamoDBContext;
            _dbConfig = dbConfig.Value;
        }

        public async Task SaveBatchAsync(List<PricingTask> pricingTasks)
        {
            var dynamoDBOperationConfig = new DynamoDBOperationConfig
            {
                OverrideTableName = _dbConfig.PricingTaskTable
            };
            var pricingTaskBatch = _dynamoDBContext.CreateBatchWrite<PricingTask>(dynamoDBOperationConfig);
            pricingTaskBatch.AddPutItems(pricingTasks);
            await pricingTaskBatch.ExecuteAsync();
        }
        public async Task<PricingInstrument> GetPricingInstruments()
        {
            return await Task.FromResult(ConstantInstruments.GetBaseInstruments());
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AWSLambdaTestProj.Models;

namespace AWSLambdaTestProj.Tests
{
    internal static class MockData
    {
        public static List<PricingTask> GenerateBatches()
        {
 
            var taskId = "strtest";
           
            var pricingTaskList = new List<PricingTask>();
            var pricingTask = new PricingTask
            {
                Task = taskId
                
            };
            pricingTaskList.Add(pricingTask);
            return pricingTaskList;
        }
         
    }
}

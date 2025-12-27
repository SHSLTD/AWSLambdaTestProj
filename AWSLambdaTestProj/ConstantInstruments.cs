using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AWSLambdaTestProj.Models;

namespace AWSLambdaTestProj
{
    public static class ConstantInstruments
    {
        public static PricingInstrument GetBaseInstruments()
        {
            var pricingRequest = new PricingInstrument
            {
                Universe = GenerateUniverse(),
                Fields = new List<string> { "one", "two"},
                Outputs = GenerateOutput()

            };
            return pricingRequest;
        }

        private static List<Universe> GenerateUniverse()
        {
            var universeList = new List<Universe>();
            var universe = new Universe
            {
                Name = "Bond"
            };
            universeList.Add(universe);
            return universeList;
        }

        private static List<string> GenerateOutput()
        {
            var outputList = new List<string>
            {
                "Headers",
                "Data"
            };
            return outputList;
        }
    }
}

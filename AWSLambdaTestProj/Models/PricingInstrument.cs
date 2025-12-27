using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace AWSLambdaTestProj.Models
{
    public class PricingInstrument
    {
        [JsonPropertyName("fields")]
        public List<string>? Fields { get; set; }
        [JsonPropertyName("outputs")]
        public List<string>? Outputs { get; set; }
        [JsonPropertyName("universe")]
        public List<Universe>? Universe { get; set; }
    }
}

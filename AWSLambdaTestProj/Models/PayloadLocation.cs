using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AWSLambdaTestProj.Models
{
    public class PayloadLocation
    {
        public string? Bucket { get; set; }
        public string? Key { get; set; }    
    }
}

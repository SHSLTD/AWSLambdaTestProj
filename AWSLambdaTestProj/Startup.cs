using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.FeatureManagement;

namespace AWSLambdaTestProj
{
    public class Startup
    {
        public static IServiceProvider CreateServiceProvider()
        {
            var serviceCollection = new ServiceCollection();

            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsetings.json", false, true)
                .AddJsonFile("appsettings.Development.json", true)
                .AddEnvironmentVariables()
                .Build();
            configurationServices(serviceCollection, configuration);
            var services = serviceCollection.BuildServiceProvider();
            return services;
        }

        private static void configurationServices(IServiceCollection serviceCollection, IConfiguration configuration)
        {
            serviceCollection.AddOptions();
            serviceCollection.Configure<DBConfig>(options => configuration.GetSection(nameof(DBConfig)).Bind(options));
            serviceCollection.AddSingleton(configuration).AddFeatureManagement();
            //serviceCollection.AddScoped<ITestTaskRepo, TestTaskRepo>();
            serviceCollection.AddTransient<IDynamoDBContext, DynamoDBContext>(db => new DynamoDBContext(new AmazonDynamoDBClient()));
            serviceCollection.Configure<AppSettings>(options => configuration.GetSection("AppSettings").Bind(options));
            serviceCollection.AddLogging(x => x.AddLambdaLogger());

        }
    }
}

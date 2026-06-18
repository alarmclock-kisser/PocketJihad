using Microsoft.Extensions.Configuration;
using PocketJihad.Runtime;
using PocketJihad.Shared;

namespace PocketJihad.Cli
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Read configuration from appsettings.json
            AppSettings configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .Build()
                .Get<AppSettings>() ?? new AppSettings();

            // Create LlamaService
            var llama = new LlamaService(configuration);

            
        }
    }
}

using Microsoft.AspNetCore.Builder;
using Serilog;

namespace CargoManagement.Infrastructure.Logging
{
    public static class SerilogConfiguration
    {
        public static void AddLoggingConfiguration(this ConfigureHostBuilder host)
        {
            host.UseSerilog((context, configuration) => configuration.ReadFrom.Configuration(context.Configuration));
        }
    }
}

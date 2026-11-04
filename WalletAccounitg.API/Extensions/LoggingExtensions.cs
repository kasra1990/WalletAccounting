using Serilog;
using Serilog.Formatting.Json;

namespace WalletAccounting.API.Extensions;

public static class LoggingExtensions
{
    extension(WebApplicationBuilder builder)
    {
        public ILoggingBuilder AddLog()
        {
            return builder.Logging.AddSerilog(ConfigLogger());
        }
    }

    private static Serilog.ILogger ConfigLogger()
    {
        var logger = new LoggerConfiguration()
            // .WriteTo.File(formatter: new JsonFormatter(), 
            //     Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs/log.txt"), 
            //     rollingInterval: RollingInterval.Day, retainedFileCountLimit: 90)
            .WriteTo.Console()
            .WriteTo.Seq("http://localhost:5341")
            .CreateLogger();
        return logger;
    }
}
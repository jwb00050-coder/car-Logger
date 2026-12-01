using System.Diagnostics;

namespace Car_logger
{
    public class TraceLogger : ILogger
    {
        public void LogMessage(string message, IDateTimeGenerator dt)
        {
            Debug.WriteLine($"{message} at {dt.GetLogDateTime()}");
        }
    }
}

using System.Windows;

namespace Car_logger
{
    public class MessageBoxLogger : ILogger
    {
        public void LogMessage(string message, IDateTimeGenerator dt)
        {
            MessageBox.Show($"{message} at {dt.GetLogDateTime()}");
        }
    }
}

namespace Car_logger
{
    public interface ILogger
    {
        void LogMessage(string message, IDateTimeGenerator dt);
    }
}

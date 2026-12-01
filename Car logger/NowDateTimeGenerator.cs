namespace Car_logger
{
    public class NowDateTimeGenerator : IDateTimeGenerator
    {
        public DateTime GetLogDateTime()
        {
            return DateTime.Now;
        }
    }
}

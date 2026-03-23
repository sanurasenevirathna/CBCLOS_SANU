namespace CBCFLOS_Backend.Brokers.DateTimes
{
    public class DateTimeBroker : IDateTimeBroker
    {
        public DateTimeOffset GetCurrentDateTime()
        {
            return DateTimeOffset.UtcNow;
        }
    }
}

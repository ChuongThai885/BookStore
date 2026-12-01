namespace Product.Application.Contract
{
    public class OrderTouchedEvent
    {
        public Guid BookId { get; set; }
        public DateTimeOffset Timestamp { get; set; }
    }
}

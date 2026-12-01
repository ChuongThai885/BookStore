using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Common.Messaging.Contracts
{
    public class OrderRejectedEvent
    {
        public Guid OrderId { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}

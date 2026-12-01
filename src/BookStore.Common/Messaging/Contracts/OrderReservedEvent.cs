using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Common.Messaging.Contracts
{
    public class OrderReservedEvent
    {
        public Guid OrderId { get; set; }
    }
}

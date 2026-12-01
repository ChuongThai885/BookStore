using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Common.Messaging.Contracts
{
    public class ReserveStockEvent
    {
        public Guid OrderId { get; set; }
        public IEnumerable<CartItemDTO> Items { get; set; } = [];
    }
    public class CartItemDTO
    {
        public Guid BookId { get; set; }
        public int Amount { get; set; }
    }
}

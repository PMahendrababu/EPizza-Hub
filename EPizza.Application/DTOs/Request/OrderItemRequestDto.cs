namespace EPizza.Application.DTOs.Request
{
    public class OrderItemRequestDto
    {
        public int ItemId { get; set; }
        public decimal UnitPrice {  get; set; }
        public int Quantity { get; set; }
        public decimal Total { get; set; }
    }
}

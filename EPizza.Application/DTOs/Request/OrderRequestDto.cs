namespace EPizza.Application.DTOs.Request
{
    public class OrderRequestDto
    {
        public string OrderId {  get; set; }
        public string Street { get; set; }
        public string ZipCode { get; set; }
        public string City { get; set; }
        public string Locality { get; set; }
        public string PhoneNumber { get; set; }

        public List<OrderItemRequestDto> OrderItems {  get; set; }
    }
}

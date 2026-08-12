namespace EPizza.UI.Models.ViewModels
{
    public class ReceiptViewModel
    {
        public string Id { get; set; } = default!;

        public string TransactionId { get; set; } = default!;  // will come from RazorPay

        public decimal Tax { get; set; }

        public string Currency { get; set; } = default!;

        public decimal Total { get; set; }

        public string Email { get; set; } = default!;

        public string Status { get; set; } = default!;

        public Guid CartId { get; set; }

        public decimal GrandTotal { get; set; }

        public DateTime CreatedDate { get; set; }

        public int UserId { get; set; }
    }
}
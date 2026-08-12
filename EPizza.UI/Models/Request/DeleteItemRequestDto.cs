namespace EPizza.UI.Models.Request
{
    public class DeleteItemRequestDto
    {
        public int ItemId { get; set; }
        public Guid CartId { get; set; }
    }
}

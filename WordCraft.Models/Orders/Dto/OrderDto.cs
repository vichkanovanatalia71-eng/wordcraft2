namespace WordCraft.Models.Orders.Dto;

public class OrderDto
{
    public int Id { get; set; }
    public Guid UserId { get; set; }
    public Guid TranslatorId { get; set; }
    public DateTime OrderDate { get; set; }
    public string Comment { get; set; }
    public bool IsArchived { get; set; }
}
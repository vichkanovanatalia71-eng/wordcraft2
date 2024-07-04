namespace WordCraft.Models.Orders;

public class AddOrderRequest
{
    public DateTime OrderDate { get; set; }
    public string Comment { get; set; }
}
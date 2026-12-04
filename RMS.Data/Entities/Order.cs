
namespace RMS.Data.Entities;

public class Order
{
    public int Id { get; set; }

    public int OrderNumber { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public int TableNumber { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public int StaffMemberId { get; set; }

    public StaffMember? StaffMember { get; set; }

    public List<OrderItem> Items { get; set; } = new();
}

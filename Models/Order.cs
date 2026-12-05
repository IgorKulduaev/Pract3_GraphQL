namespace ConstructionCompany.Models;
public enum OrderStatus { New, InProgress, Completed }

public class Order {
    public int Id { get; set; }
    public int ClientId { get; set; }
    public Client Client { get; set; } = null!;
    public string Description { get; set; } = string.Empty;
    public OrderStatus Status { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TotalCost { get; set; }
    public decimal PaidAmount { get; set; }
    public ICollection<Work> Works { get; set; } = new List<Work>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}

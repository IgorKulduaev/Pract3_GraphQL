namespace ConstructionCompany.Models;
public class Work {
    public int Id { get; set; }
    public int TeamMemberId { get; set; }
    public TeamMember TeamMember { get; set; } = null!;
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public string Description { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public decimal Cost { get; set; }
}

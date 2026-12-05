namespace ConstructionCompany.Models;
public class TeamMember {
    public int Id { get; set; }
    public int TeamId { get; set; }
    public Team Team { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public ICollection<Work> Works { get; set; } = new List<Work>();
}

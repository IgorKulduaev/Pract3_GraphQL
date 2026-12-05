using Microsoft.EntityFrameworkCore;
using ConstructionCompany.Models;

namespace ConstructionCompany.Data;
public class ApplicationDbContext : DbContext {
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<TeamMember> TeamMembers => Set<TeamMember>();
    public DbSet<Work> Works => Set<Work>();
    public DbSet<Payment> Payments => Set<Payment>();
}

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ConstructionCompany.Models;
using ConstructionCompany.Data;

namespace ConstructionCompany.GraphQL;

public class Query
{
    public IEnumerable<Client> AllClients([Service] ApplicationDbContext db)
    {
        return db.Clients.ToList();
    }

    public IEnumerable<Order> ClientOrders(int clientId, [Service] ApplicationDbContext db)
    {
        return db.Orders.Where(o => o.ClientId == clientId).ToList();
    }

    public IEnumerable<Team> AllTeams([Service] ApplicationDbContext db)
    {
        return db.Teams.Include(t => t.Members).ToList();
    }

    public IEnumerable<Work> TeamWorks(int teamId, DateTime from, DateTime to, [Service] ApplicationDbContext db)
    {
        return db.Works
            .Include(w => w.TeamMember)
            .Where(w => w.TeamMember.TeamId == teamId && w.Date >= from && w.Date <= to)
            .ToList();
    }

    public decimal TotalOrderCost([Service] ApplicationDbContext db)
    {
        return db.Orders.Sum(o => o.TotalCost);
    }

    public decimal TeamWorkCost(int teamId, [Service] ApplicationDbContext db)
    {
        return db.Works
            .Include(w => w.TeamMember)
            .Where(w => w.TeamMember.TeamId == teamId)
            .Sum(w => w.Cost);
    }

    public IEnumerable<Order> OverdueOrders([Service] ApplicationDbContext db)
    {
        return db.Orders
            .Include(o => o.Client)
            .Where(o => o.EndDate < DateTime.Now && o.Status != OrderStatus.Completed)
            .ToList();
    }

    public IEnumerable<Order> NextMonthOrders([Service] ApplicationDbContext db)
    {
        return db.Orders
            .Where(o => o.EndDate >= DateTime.Now && o.EndDate <= DateTime.Now.AddMonths(1))
            .ToList();
    }

    public IEnumerable<PaymentReportItem> PaymentsReport([Service] ApplicationDbContext db)
    {
        return db.Payments
            .Include(p => p.Order)
            .Include(p => p.Order.Client)
            .GroupBy(p => p.Order.Client.Name)
            .Select(g => new PaymentReportItem
            {
                ClientName = g.Key,
                TotalPaid = g.Sum(p => p.Amount)
            })
            .ToList();
    }

    public IEnumerable<DebtReportItem> DebtReport([Service] ApplicationDbContext db)
    {
        return db.Orders
            .Include(o => o.Client)
            .Where(o => o.TotalCost > o.PaidAmount)
            .Select(o => new DebtReportItem
            {
                ClientName = o.Client.Name,
                TotalDebt = o.TotalCost - o.PaidAmount
            })
            .ToList();
    }
}

public class PaymentReportItem
{
    public string ClientName { get; set; } = string.Empty;
    public decimal TotalPaid { get; set; }
}

public class DebtReportItem
{
    public string ClientName { get; set; } = string.Empty;
    public decimal TotalDebt { get; set; }
}
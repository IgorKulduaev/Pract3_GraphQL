using Microsoft.EntityFrameworkCore;
using ConstructionCompany.Models;
using ConstructionCompany.Data;

namespace ConstructionCompany.Data;

public static class SeedData
{
    public static void EnsureDbCreated(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        db.Database.EnsureCreated();

        if (db.Clients.Any()) return;

        var client1 = new Client { Name = "Иванов И.И.", Phone = "+7-900-111-22-33", Email = "ivanov@mail.ru" };
        var client2 = new Client { Name = "Петров П.П.", Phone = "+7-900-444-55-66", Email = "petrov@mail.ru" };
        db.Clients.AddRange(client1, client2);

        var order1 = new Order { Client = client1, Description = "Ремонт квартиры", Status = OrderStatus.InProgress, StartDate = DateTime.Now.AddDays(-10), EndDate = DateTime.Now.AddDays(10), TotalCost = 100000, PaidAmount = 50000 };
        var order2 = new Order { Client = client1, Description = "Замена окон", Status = OrderStatus.Completed, StartDate = DateTime.Now.AddDays(-30), EndDate = DateTime.Now.AddDays(-10), TotalCost = 50000, PaidAmount = 50000 };
        var order3 = new Order { Client = client2, Description = "Строительство бани", Status = OrderStatus.New, StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(30), TotalCost = 300000, PaidAmount = 0 };
        db.Orders.AddRange(order1, order2, order3);

        var team1 = new Team { Name = "Бригада №1" };
        var member1 = new TeamMember { Team = team1, Name = "Сидоров С.С.", Position = "Прораб" };
        var member2 = new TeamMember { Team = team1, Name = "Козлов К.К.", Position = "Разнорабочий" };
        team1.Members.Add(member1);
        team1.Members.Add(member2);
        db.Teams.Add(team1);

        var work1 = new Work { TeamMember = member1, Order = order1, Description = "Укладка плитки", Date = DateTime.Now.AddDays(-5), Cost = 15000 };
        var work2 = new Work { TeamMember = member2, Order = order1, Description = "Штукатурка стен", Date = DateTime.Now.AddDays(-3), Cost = 10000 };
        db.Works.AddRange(work1, work2);

        var payment1 = new Payment { Order = order1, Amount = 50000, Date = DateTime.Now.AddDays(-5) };
        db.Payments.Add(payment1);

        db.SaveChanges();
    }
}

using ConstructionCompany.Data;
using ConstructionCompany.GraphQL;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Настройка базы данных (SQLite)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=construction.db"));

// 2. Настройка GraphQL (HotChocolate)
builder.Services.AddGraphQLServer()
    .AddQueryType<Query>()
    .AddEntityFrameworkSources()
    .AddEntityFrameworkDbContext<ApplicationDbContext>();

// 3. Настройка MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// 4. Инициализация базы данных с тестовыми данными
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();
    Data.SeedData.EnsureDbCreated(scope.ServiceProvider);
}

// 5. Настройка маршрутов
app.UseStaticFiles();

// GraphQL
app.UseGraphQLPathBuilder("/graphql");
app.UseGraphQLPlayground("/graphql");

// MVC fallback
app.MapControllerFallback("{controller}/{action}/{id?}");
app.MapFallbackToFile("index.html");

app.Run();
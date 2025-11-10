using Microsoft.EntityFrameworkCore;
using PricingApi.Data;
using PricingApi.Services;
using PricingApi.Rules;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=pricing.db"));

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IDiscountRuleRepository, DiscountRuleRepository>();
builder.Services.AddScoped<IPricingService, PricingService>();

// Register discount rules (factory can load from DB; here we add two sample rules for demo)
builder.Services.AddScoped<Func<IEnumerable<IDiscountRule>>>(sp => () =>
{
    var repo = sp.GetRequiredService<IDiscountRuleRepository>();
    var rules = repo.GetActiveRules().Result;
    // Convert DB rules to runtime rule implementations
    var list = new List<IDiscountRule>();
    foreach (var dr in rules)
    {
        if (dr.RuleType == "BUY_X_GET_Y")
        {
            var p = System.Text.Json.JsonDocument.Parse(dr.Parameters);
            int x = p.RootElement.GetProperty("x").GetInt32();
            int y = p.RootElement.GetProperty("y").GetInt32();
            // For simplicity pick the first linked product as target
            if (dr.Products.Any())
            {
                var pid = dr.Products.First().ProductId;
                list.Add(new BuyXGetYFreeRule(dr.Code, dr.DisplayName, pid, x, y, dr.Priority));
            }
        }
        else if (dr.RuleType == "PERCENT_OFF")
        {
            var p = System.Text.Json.JsonDocument.Parse(dr.Parameters);
            decimal percent = p.RootElement.GetProperty("percentage").GetDecimal();
            list.Add(new PercentOffRule(dr.Code, dr.DisplayName, dr.Products.Select(p=>p.ProductId).ToList(), percent, dr.Priority));
        }
    }
    return list.AsEnumerable();
});

// Add CORS services
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy => policy.WithOrigins("http://localhost:5173")
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials());
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Initialize DB & seed
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    DbSeeder.Seed(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Use CORS before routing
app.UseCors("AllowFrontend");
app.UseRouting();
app.UseHttpsRedirection();
app.MapControllers();

app.Run();

// using BlazingPizza.Services;
// using BlazingPizza.Data;

// var builder = WebApplication.CreateBuilder(args);

// builder.Services.AddRazorPages();
// builder.Services.AddServerSideBlazor();

// builder.Services.AddHttpClient();
// builder.Services.AddSqlite<PizzaStoreContext>("Data Source=pizza.db");

// builder.Services.AddScoped<OrderState>();


// var app = builder.Build();

// if (!app.Environment.IsDevelopment())
// {
//     app.UseExceptionHandler("/Error");
// }

// app.UseStaticFiles();
// app.UseRouting();

// app.MapRazorPages();
// app.MapBlazorHub();

// app.MapControllers();

// app.MapFallbackToPage("/_Host");

// app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");

// // Initialize the database
// var scopeFactory = app.Services.GetRequiredService<IServiceScopeFactory>();
// using (var scope = scopeFactory.CreateScope())
// {
//     var db = scope.ServiceProvider.GetRequiredService<PizzaStoreContext>();
// }

// app.Run();




using BlazingPizza.Services;
using BlazingPizza.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// UI
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// API
builder.Services.AddControllers();
builder.Services.AddHttpClient();

// 🔥 SINGLE DATABASE LOCATION (VERY IMPORTANT)
var dbPath = Path.Combine(AppContext.BaseDirectory, "pizza.db");

builder.Services.AddSqlite<PizzaStoreContext>($"Data Source={dbPath}");

builder.Services.AddScoped<OrderState>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRouting();

app.MapRazorPages();
app.MapBlazorHub();
app.MapControllers();
app.MapFallbackToPage("/_Host");

// 🔥 FIX DATABASE INITIALIZATION
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PizzaStoreContext>();

    // 🔥 SAFE INIT (DO NOT RESEED EVERY RUN)
    db.Database.EnsureCreated();

    // 🔥 ONLY SEED IF EMPTY
    if (!db.Specials.Any())
    {
        SeedData.Initialize(db);
        Console.WriteLine("✅ Database seeded");
    }
    else
    {
        Console.WriteLine("ℹ️ Database already seeded");
    }

    Console.WriteLine("DB READY → " + db.Database.GetDbConnection().DataSource);
}

app.Run();
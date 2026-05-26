// using Microsoft.AspNetCore.Mvc;
// using Microsoft.EntityFrameworkCore;
// using BlazingPizza.Data;

// namespace BlazingPizza;

// [Route("orders")]
// [ApiController]
// public class OrdersController : Controller
// {
//     private readonly PizzaStoreContext _db;

//     public OrdersController(PizzaStoreContext db)
//     {
//         _db = db;
//     }

//     [HttpGet]
//     public async Task<ActionResult<List<OrderWithStatus>>> GetOrders()
//     {
//         Console.WriteLine("DB PATH: " + _db.Database.GetDbConnection().DataSource);
//         Console.WriteLine("ORDER COUNT: " + _db.Orders.Count());
//         var orders = await _db.Orders
//         .Include(o => o.Pizzas).ThenInclude(p => p.Special)
//         .Include(o => o.Pizzas).ThenInclude(p => p.Toppings).ThenInclude(t => t.Topping)
//         .OrderByDescending(o => o.CreatedTime)
//         .ToListAsync();

//         return orders.Select(o => OrderWithStatus.FromOrder(o)).ToList();
//     }

//     [HttpPost]
//     public async Task<ActionResult<int>> PlaceOrder(Order order)
//     {
//         order.CreatedTime = DateTime.Now;

//         // Enforce existence of Pizza.SpecialId and Topping.ToppingId
//         // in the database - prevent the submitter from making up
//         // new specials and toppings
//         foreach (var pizza in order.Pizzas)
//         {
//             pizza.SpecialId = pizza.Special.Id;
//             pizza.Special = null;
//         }

//         _db.Orders.Add(order);
//         await _db.SaveChangesAsync();

//         return order.OrderId;
//     }
// }





using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlazingPizza.Data;

namespace BlazingPizza;

[Route("orders")]
[ApiController]
public class OrdersController : Controller
{
    private readonly PizzaStoreContext _db;

    public OrdersController(PizzaStoreContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<OrderWithStatus>>> GetOrders()
    {
        Console.WriteLine("DB PATH: " + _db.Database.GetDbConnection().DataSource);
        Console.WriteLine("ORDER COUNT: " + _db.Orders.Count());

        var orders = await _db.Orders
            .Include(o => o.Pizzas).ThenInclude(p => p.Special)
            .Include(o => o.Pizzas).ThenInclude(p => p.Toppings).ThenInclude(t => t.Topping)
            .OrderByDescending(o => o.CreatedTime)
            .ToListAsync();

        return orders.Select(o => OrderWithStatus.FromOrder(o)).ToList();
    }

    [HttpPost]
    public async Task<ActionResult<int>> PlaceOrder(Order order)
    {
        // ✅ ADD DEBUG LINE HERE (FIRST THING)
        Console.WriteLine("🔥 POST /orders HIT");
        Console.WriteLine($"🔥 RECEIVED PIZZAS: {order.Pizzas?.Count ?? 0}");

        order.CreatedTime = DateTime.Now;

        // Safety check (optional but useful)
        if (order.Pizzas == null || order.Pizzas.Count == 0)
        {
            Console.WriteLine("⚠️ WARNING: Order received with NO pizzas!");
        }

        // Enforce FK integrity
        foreach (var pizza in order.Pizzas)
        {
            pizza.SpecialId = pizza.Special.Id;
            pizza.Special = null;
        }

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        Console.WriteLine($"✅ ORDER SAVED: {order.OrderId}");

        return order.OrderId;
    }
}
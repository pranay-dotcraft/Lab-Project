using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.EntityFrameworkCore;
using shoppingwebapi.Data;

namespace shoppingwebapi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
    }


public static class orderEndpoints
{
	public static void MaporderEndpoints (this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/order").WithTags(nameof(order));

        group.MapGet("/", async (dataDbcontext db) =>
        {
            return await db.orders.ToListAsync();
        })
        .WithName("GetAllorders")
        .WithOpenApi();

        group.MapGet("/{id}", async Task<Results<Ok<order>, NotFound>> (int id, dataDbcontext db) =>
        {
            return await db.orders.AsNoTracking()
                .FirstOrDefaultAsync(model => model.Id == id)
                is order model
                    ? TypedResults.Ok(model)
                    : TypedResults.NotFound();
        })
        .WithName("GetorderById")
        .WithOpenApi();

        group.MapPut("/{id}", async Task<Results<Ok, NotFound>> (int id, order order, dataDbcontext db) =>
        {
            var affected = await db.orders
                .Where(model => model.Id == id)
                .ExecuteUpdateAsync(setters => setters
                  .SetProperty(m => m.Id, order.Id)
                  .SetProperty(m => m.productid, order.productid)
                  .SetProperty(m => m.name, order.name)
                  .SetProperty(m => m.adderss, order.adderss)
                  .SetProperty(m => m.phone, order.phone)
                  );
            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("Updateorder")
        .WithOpenApi();

        group.MapPost("/", async (order order, dataDbcontext db) =>
        {
            db.orders.Add(order);
            await db.SaveChangesAsync();
            return TypedResults.Created($"/api/order/{order.Id}",order);
        })
        .WithName("Createorder")
        .WithOpenApi();

        group.MapDelete("/{id}", async Task<Results<Ok, NotFound>> (int id, dataDbcontext db) =>
        {
            var affected = await db.orders
                .Where(model => model.Id == id)
                .ExecuteDeleteAsync();
            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("Deleteorder")
        .WithOpenApi();
    }
}}

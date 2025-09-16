using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using OrderSummary.Application;
using OrderSummary.Infrastructure;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Serilog (basic)
builder.Host.UseSerilog((ctx, cfg) =>
{
    cfg.ReadFrom.Configuration(ctx.Configuration)
       .Enrich.FromLogContext()
       .WriteTo.Console();
});

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

// API versioning (basic – can refine later)
builder.Services.AddApiVersioning(o =>
{
    o.AssumeDefaultVersionWhenUnspecified = true;
    o.DefaultApiVersion = new ApiVersion(1, 0);
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    var xml = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var path = Path.Combine(AppContext.BaseDirectory, xml);
    if (File.Exists(path))
        o.IncludeXmlComments(path);
});

// CORS (simple dev policy)
builder.Services.AddCors(o =>
{
    o.AddPolicy("dev", p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseCors("dev");
}

// Minimal endpoints (expand to vertical slice / MediatR pattern later)
app.MapGet("/health", () =>
    Results.Ok(new { status = "ok", service = "OrderSummary", utc = DateTime.UtcNow }))
    .WithName("Health")
    .WithOpenApi();

app.MapGet("/api/v{version:apiVersion}/orders/{orderId:guid}/summary",
    (Guid orderId) =>
    {
        // TODO: Replace with Application layer query
        return Results.Ok(new
        {
            OrderId = orderId,
            LineCount = 3,
            Total = 129.99m,
            Currency = "USD",
            LastUpdatedUtc = DateTime.UtcNow
        });
    })
    .WithName("GetOrderSummary")
    .Produces(StatusCodes.Status200OK)
    .ProducesProblem(StatusCodes.Status404NotFound)
    .WithOpenApi();

app.Run();
using System.Linq;
using Mes.WebApi.Models;
using Mes.WebApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Register TestOrderStore as a singleton
builder.Services.AddSingleton<TestOrderStore>();

var app = builder.Build();

// Load persisted MES history on startup
var store = app.Services.GetRequiredService<TestOrderStore>();
store.Load();

// GET: real-time current state
app.MapGet("/testorders", (TestOrderStore s) =>
{
    return Results.Ok(s.GetAll());
});

// GET: single order by fiberId
app.MapGet("/testorders/{fiberId}", (string fiberId, TestOrderStore s) =>
{
    var order = s.GetAll().FirstOrDefault(o => o.FiberId == fiberId);
    return order is null ? Results.NotFound() : Results.Ok(order);
});

// GET: full historical list
app.MapGet("/testhistory", (TestOrderStore s) =>
{
    return Results.Ok(s.GetHistory());
});

// GET: alias /history -> returns full historical list
app.MapGet("/history", (TestOrderStore s) =>
{
    return Results.Ok(s.GetHistory());
});

// GET: benches -> list of benches observed in history
app.MapGet("/benches", (TestOrderStore store) =>
{
    return store.GetBenches();
});

// POST: receive new test result from MsmqBridge
app.MapPost("/testresults", (TestResultMessage msg, TestOrderStore s) =>
{
    store.ApplyTestResult(msg);
    return Results.Ok();
});

// GET: root endpoint with basic info
app.MapGet("/", () =>
{
    return new
    {
        name = "MiniMESDemo",
        version = "1.0",
        endpoints = new[]
        {
            "/testresults   (POST)",
            "/testorders    (GET)",
            "/testorders/{fiberId} (GET, optional)",
            "/history       (GET)",
            "/benches       (GET)"
        }
    };
});


app.Run();
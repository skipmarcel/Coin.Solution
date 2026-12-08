using System.ComponentModel.DataAnnotations;
using Coin.Core;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddValidation();      // .NET 10: validates [Range], [Required] etc. on minimal API inputs
builder.Services.AddHealthChecks();
builder.Services.AddSingleton<ChangeCalculator>(); // stateless, so one shared instance is fine

var app = builder.Build();

app.UseExceptionHandler(new ExceptionHandlerOptions
{
    // Malformed input (e.g. text where a number belongs) is the caller's mistake: 400, not 500.
    StatusCodeSelector = ex => ex is BadHttpRequestException bad ? bad.StatusCode : StatusCodes.Status500InternalServerError,
});

// Interactive docs: always in Development; elsewhere only when ApiDocs:Enabled is true.
if (app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("ApiDocs:Enabled"))
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// POST /api/change  { "amountDue": 13.35, "amountTendered": 50.00 }
app.MapPost("/api/change", (ChangeRequest request, ChangeCalculator calculator) =>
    {
        try
        {
            return Results.Ok(calculator.MakeChange(request.AmountDue, request.AmountTendered));
        }
        catch (ArgumentException ex) // includes ArgumentOutOfRangeException
        {
            // Business-rule failure (e.g. underpayment): 400 with a readable message.
            // ArgumentException appends " (Parameter 'x')", which is useful in logs but noise for clients.
            var detail = ex.ParamName is null ? ex.Message : ex.Message.Replace($" (Parameter '{ex.ParamName}')", "");
            return Results.Problem(title: "Invalid request", detail: detail, statusCode: StatusCodes.Status400BadRequest);
        }
    })
    .WithName("MakeChange")
    .WithSummary("Calculates change and the bills/coins to return.")
    .Produces<ChangeResult>()
    .ProducesProblem(StatusCodes.Status400BadRequest);

// Used by hosting platforms (Azure, Docker, Kubernetes) to check the service is alive.
app.MapHealthChecks("/health");

app.Run();

public record ChangeRequest(
    [Range(0, 1_000_000)] decimal AmountDue,
    [Range(0, 1_000_000)] decimal AmountTendered);

public partial class Program;

// using: imports the namespace of our DTOs (API contracts),
// i.e. the Contracts/CreateCaptureRequest.cs file in this project.
using Capstone.ThoughtsLog.Controllers.Contracts;

// Creates the web application "builder": reads configuration
// (appsettings.json, environment variables, command line) and prepares services.
// Reference: https://learn.microsoft.com/aspnet/core/fundamentals/configuration/
var builder = WebApplication.CreateBuilder(args);

// Registers the OpenAPI specification generator in the DI container,
// used to document/test the endpoints (e.g. /openapi/v1.json).
// Reference: https://learn.microsoft.com/aspnet/core/fundamentals/openapi/
builder.Services.AddOpenApi();

// Builds the actual app instance: from here on, "app" is our WebApplication.
var app = builder.Build();

// In Development, exposes the /openapi/v1.json endpoint describing the API.
// In Production it stays disabled (API docs are not exposed publicly).
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Middleware that redirects HTTP requests to HTTPS (traffic security).
// Reference: https://learn.microsoft.com/aspnet/core/security/enforcing-ssl/
app.UseHttpsRedirection();

// Defines a minimal endpoint: answers HTTP POST requests on the /record URL.
// The "request" parameter is automatically deserialized from the JSON body.
// Reference: https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis/
app.MapPost("/capture", (CreateCaptureRequest request) =>
{
    // Creates an anonymous object with the capture data to return to the client.
    // (Id is hardcoded: in the future it will come from storage.)
    var capture = new
    {
        Id = 1,
        request.Text,
        CreatedAt = DateTime.Now
    };

    // Returns HTTP 201 "Created": includes the Location header
    // with the URL of the newly created resource, plus its content in the body.
    // Reference: https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis/responses/
    return Results.Created($"/capture/{capture.Id}", capture);
});

// Starts the web server and puts the app in listening mode.
// The program keeps running until stopped (e.g. Ctrl+C).
app.Run();

// Leftover record from the "weatherforecast" template: no longer used by any endpoint.
record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}

// using: imports the namespace of our DTOs (API contracts),
// i.e. the Contracts/CreateCaptureRequest.cs file in this project.
using Capstone.ThoughtsLog.Api.Contracts;
using Capstone.ThoughtsLog.Domain.Entities;
using Capstone.ThoughtsLog.Domain.Services;
using Capstone.ThoughtsLog.Infrastructure.Services;

// Creates the web application "builder": reads configuration
// (appsettings.json, environment variables, command line) and prepares services.
// Reference: https://learn.microsoft.com/aspnet/core/fundamentals/configuration/
var builder = WebApplication.CreateBuilder(args);

// Registers the OpenAPI specification generator in the DI container,
// used to document/test the endpoints (e.g. /openapi/v1.json).
// Reference: https://learn.microsoft.com/aspnet/core/fundamentals/openapi/
builder.Services.AddOpenApi();

builder.Services.AddSingleton<IClassificationExtractor, MockClassificationExtractor>();
builder.Services.AddSingleton<IDurationExtractor, MockDurationExtractor>();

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

// Defines a minimal endpoint: answers HTTP POST requests on the /capture URL.
// The "request" parameter is automatically deserialized from the JSON body.
// Reference: https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis/
app.MapPost("/capture", (CreateCaptureRequest request,
    IDurationExtractor durationExtractor,
    IClassificationExtractor categoriesExtractor) =>
{
    // Creates a Capture object
    var capture = Capture.CreateCapture(request.Text);
    capture.SetSaved("storageAccount"); // placeholder path until blob storage is wired up

    var duration = durationExtractor.ExtractDuration(capture);
    var classification = categoriesExtractor.ExtractClassification(capture);
    capture.SetProcessed(classification, duration);

    // Returns HTTP 201 "Created": includes the Location header
    // with the URL of the newly created resource, plus its content in the body.
    // Reference: https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis/responses/
    // TODO: create a GET endpoint to avoid 404 errors on this address.
    return Results.Created($"/capture/{capture.Id}", capture);
});

// Starts the web server and puts the app in listening mode.
// The program keeps running until stopped (e.g. Ctrl+C).
app.Run();

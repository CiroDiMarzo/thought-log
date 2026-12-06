// using: importa il namespace dei nostri DTO (contratti dell'API),
// cioè il file Contracts/CreateRecordRequest.cs dello stesso progetto.
using Capstone.ThoughtsLog.Controllers.Contracts;

// Crea il "builder" dell'applicazione web: legge la configurazione
// (appsettings.json, variabili d'ambiente, riga di comando) e prepara i servizi.
// Riferimento: https://learn.microsoft.com/aspnet/core/fundamentals/configuration/
var builder = WebApplication.CreateBuilder(args);

// Registra nel "contenitore dei servizi" (Dependency Injection) il generatore
// di specifiche OpenAPI, usato per documentare/testare gli endpoint (es. /openapi/v1.json).
// Riferimento: https://learn.microsoft.com/aspnet/core/fundamentals/openapi/
builder.Services.AddOpenApi();

// Costruisce l'istanza concreta dell'app: da qui in poi "app" è la nostra WebApplication.
var app = builder.Build();

// In ambiente di sviluppo espone l'endpoint /openapi/v1.json con la descrizione dell'API.
// In produzione resta disattivato (non si espone la documentazione pubblicamente).
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Middleware che reindirige le richieste HTTP verso HTTPS (sicurezza del traffico).
// Riferimento: https://learn.microsoft.com/aspnet/core/security/enforcing-ssl/
app.UseHttpsRedirection();

// Definisce un endpoint minimale: risponde alle richieste HTTP POST sull'URL /record.
// Il parametro "request" viene deserializzato automaticamente dal body JSON della chiamata.
// Riferimento: https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis/
app.MapPost("/record", (CreateRecordRequest request) =>
{
    // Crea un oggetto anonimo con i dati della "cattura" da restituire al client.
    // (Id è hardcoded: in futuro arriverà dallo storage.)
    var record = new
    {
        Id = 1,
        request.Text,
        CreatedAy = DateTime.Now
    };

    // Restituisce la risposta HTTP 201 "Created": include l'header Location
    // con l'URL della risorsa appena creata e il suo contenuto nel body.
    // Riferimento: https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis/responses/
    return Results.Created($"/record/{record.Id}", record);
});

// Avvia il server web e mette l'applicazione in ascolto delle richieste.
// Da qui il programma resta in esecuzione finché non viene fermato (es. Ctrl+C).
app.Run();

// Record residuo del template "weatherforecast": non è più usato da nessun endpoint.
record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}

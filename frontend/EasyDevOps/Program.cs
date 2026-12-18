var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var versie = Environment.GetEnvironmentVariable("APP_VERSION") ?? "lokaal";

app.MapGet("/", () => Results.Content($$"""
    <!DOCTYPE html>
    <html lang="nl">
    <head><meta charset="utf-8"><title>EasyDevOps</title></head>
    <body style="font-family: Arial; text-align: center; margin-top: 80px">
      <pre style="color: #008b8b; font-size: 20px; display: inline-block; text-align: left">
     ___ _____ __  __
    |_ _|_   _|  \/  |
     | |  | | | |\/| |
     | |  | | | |  | |
    |___| |_| |_|  |_|
      </pre>
      <h1>EasyDevOps Portaal</h1>
      <p>Internationale Transport Maatschappij B.V.</p>
      <p>Versie: {{versie}}</p>
    </body>
    </html>
    """, "text/html; charset=utf-8"));

app.MapGet("/health", () => "OK");

app.Run();

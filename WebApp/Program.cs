using System.Runtime.InteropServices;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Content($$"""
    <!DOCTYPE html>
    <html lang="en">
    <head>
        <meta charset="UTF-8">
        <title>.NET Migration App</title>
        <style>
            body { font-family: sans-serif; display: flex; justify-content: center;
                   align-items: center; height: 100vh; margin: 0; background: #f5f5f5; }
            .card { background: white; padding: 2rem 3rem; border-radius: 8px;
                    box-shadow: 0 2px 8px rgba(0,0,0,.1); text-align: center; }
            h1 { color: #512bd4; margin-bottom: .5rem; }
            p  { color: #555; margin: 0; }
        </style>
    </head>
    <body>
        <div class="card">
            <h1>.NET Migration App</h1>
            <p>Runtime: <strong>{{RuntimeInformation.FrameworkDescription}}</strong></p>
        </div>
    </body>
    </html>
    """, "text/html"));

app.Run();

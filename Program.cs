
var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () =>
    "¡Hola Mundo! Mi primera aplicación con Docker y DevOps.");

app.Run();

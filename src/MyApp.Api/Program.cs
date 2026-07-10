using MyApp.Api.Extensions;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.AddApi();

WebApplication app = builder.Build();

await app.SeedDatabaseAsync();
app.UseApi();

app.Run();

public partial class Program;

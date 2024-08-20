using ApplicationLogSystem.Services.Interface;
using InfrastructureLogSystem.DependencyInjection;
using InfrastructureLogSystem.SignalR;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorClient",
        builder => builder.WithOrigins("https://localhost:7259")
                          .AllowAnyMethod()
                          .AllowAnyHeader());
});

// Register infrastructure services via the ServiceContainer
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddSignalR();
var app = builder.Build();

// Enable CORS policy
app.UseCors("AllowBlazorClient");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "APILogSystem API v1");
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Manual call to DoSomeDatabaseWorkAsync for testing with a string parameter
using (var scope = app.Services.CreateScope())
{
    var databaseService = scope.ServiceProvider.GetRequiredService<ISomeDatabaseService>();
    await databaseService.DoSomeDatabaseWorkAsync();
}

app.Run();

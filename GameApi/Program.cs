using Microsoft.OpenApi;
using RockPaperScissors.Infrastructure;
using RockPaperScissors.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "RockPaperScissors API", Version = "v1" });
});

// Add infrastructure (EF Core + Repositories)
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("DefaultConnection")!);

const string FrontendPolicy = "FrontendPolicy";

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: FrontendPolicy,
                      policy =>
                      {
                          policy.AllowAnyOrigin()
                                .AllowAnyHeader()
                                .AllowAnyMethod();
                      });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(FrontendPolicy);
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Asegurar que la base de datos exista (solo para desarrollo)
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.EnsureCreated(); // Crea DB y tablas si no existen
}

app.Run();
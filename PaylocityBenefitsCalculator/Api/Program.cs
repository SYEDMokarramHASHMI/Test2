using Api.Services;
using Api.Services.Strategies;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Register base strategies for the factory to use
builder.Services.AddScoped<IEmployeeCostStrategy, BaseEmployeeCostStrategy>();
builder.Services.AddScoped<IDependentCostStrategy, DependentCostStrategy>();

// Register the factory itself
builder.Services.AddScoped<PaycheckCalculatorFactory>();

// Register PaycheckCalculatorService using the factory
builder.Services.AddScoped<PaycheckCalculatorService>(provider =>
{
    var factory = provider.GetRequiredService<PaycheckCalculatorFactory>();
    return factory.CreateDefault();
});

builder.Services.AddSingleton<Api.Services.IEmployeeService, Api.Services.EmployeeServiceImpl>();
builder.Services.AddSingleton<Api.Services.IDependentService, Api.Services.DependentServiceImpl>();
builder.Services.AddSingleton<Api.Services.IEmployeeMapper, Api.Services.EmployeeMapperImpl>();


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.EnableAnnotations();
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "Employee Benefit Cost Calculation Api",
        Description = "Api to support employee benefit cost calculations"
    });
});

var allowLocalhost = "allow localhost";
builder.Services.AddCors(options =>
{
    options.AddPolicy(allowLocalhost,
        policy => { policy.WithOrigins("http://localhost:3000", "http://localhost"); });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(allowLocalhost);

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

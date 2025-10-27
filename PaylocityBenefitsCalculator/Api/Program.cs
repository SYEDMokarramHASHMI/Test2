using Api.Services;
using Api.Services.Strategies;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddScoped<IEmployeeCostStrategy, BaseEmployeeCostStrategy>();
builder.Services.AddScoped(provider =>
{
    var factory = new PaycheckCalculatorFactory();
    return factory.CreateDefault();
});


builder.Services.AddScoped<IDependentCostStrategy, DependentCostStrategy>();
//builder.Services.Decorate<IDependentCostStrategy, DependentOverFiftyDecorator>();

builder.Services.AddScoped<PaycheckCalculatorService, PaycheckCalculatorServiceImpl>();
builder.Services.AddScoped<PaycheckCalculatorFactory>();

builder.Services.AddSingleton<Api.Services.EmployeeService, Api.Services.EmployeeServiceImpl>();
builder.Services.AddSingleton<Api.Services.PaycheckCalculatorService, Api.Services.PaycheckCalculatorServiceImpl>();
builder.Services.AddSingleton<Api.Services.DependentService, Api.Services.DependentServiceImpl>();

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

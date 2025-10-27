using Api.Services.Strategies;
using Microsoft.Extensions.DependencyInjection;

namespace Api.Services;

public class PaycheckCalculatorFactory
{
    private readonly IServiceProvider _serviceProvider;

    public PaycheckCalculatorFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public PaycheckCalculatorService CreateDefault()
    {
        // Resolve services from the DI container
        var baseEmployeeStrategy = _serviceProvider.GetRequiredService<BaseEmployeeCostStrategy>();
        var baseDependentStrategy = _serviceProvider.GetRequiredService<DependentCostStrategy>();
        var employeeService = _serviceProvider.GetRequiredService<EmployeeService>();

        // Compose strategies with decorators
        IEmployeeCostStrategy employeeStrategy =
            new HighEarnerCostDecorator(baseEmployeeStrategy);

        IDependentCostStrategy dependentStrategy = new DependentOverFiftyDecorator(baseDependentStrategy);
        return new PaycheckCalculatorServiceImpl(employeeStrategy, dependentStrategy, employeeService);
    }
}

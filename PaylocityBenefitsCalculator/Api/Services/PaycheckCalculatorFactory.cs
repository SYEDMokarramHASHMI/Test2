using Api.Services.Strategies;

namespace Api.Services;

public class PaycheckCalculatorFactory
{
    public PaycheckCalculatorService CreateDefault()
    {
        // Compose strategies with decorators
        IEmployeeCostStrategy employeeStrategy =
            new HighEarnerCostDecorator(new BaseEmployeeCostStrategy());

        IDependentCostStrategy dependentStrategy =
            new DependentOverFiftyDecorator(new DependentCostStrategy());

        return new PaycheckCalculatorServiceImpl(employeeStrategy, dependentStrategy);
    }
}

using System;
using Api.Dtos.Employee;
using Api.Dtos.Employee;
using Api.Dtos.Employee;


namespace Api.Services.Strategies;

public interface IEmployeeCostStrategy
{
    decimal CalculateAnnualCost(GetEmployeeDto employee);
}


public interface IDependentCostStrategy
{
    decimal CalculateAnnualCost(GetEmployeeDto employee);
}


public class BaseEmployeeCostStrategy : IEmployeeCostStrategy
{
    private const decimal MonthlyEmployeeCost = 1000m;

    public decimal CalculateAnnualCost(GetEmployeeDto employee)
    {
        return MonthlyEmployeeCost * 12;
    }
}


public class DependentCostStrategy : IDependentCostStrategy
{
    private const decimal MonthlyDependentCost = 600m;

    public decimal CalculateAnnualCost(GetEmployeeDto employee)
    {
        decimal totalMonthly = 0;

        foreach (var dependent in employee.Dependents)
        {
            totalMonthly += MonthlyDependentCost;
        }

        return totalMonthly * 12;
    }
}

public class HighEarnerCostDecorator : IEmployeeCostStrategy
{
    private readonly IEmployeeCostStrategy _inner;
    private const decimal SalaryThreshold = 80000m;
    private const decimal ExtraRate = 0.02m;

    public HighEarnerCostDecorator(IEmployeeCostStrategy inner)
    {
        _inner = inner;
    }

    public decimal CalculateAnnualCost(GetEmployeeDto employee)
    {
        var cost = _inner.CalculateAnnualCost(employee);
        if (employee.Salary > SalaryThreshold)
        {
            cost += employee.Salary * ExtraRate;
        }
        return cost;
    }
}

public class DependentOverFiftyDecorator : IDependentCostStrategy
{
    private readonly IDependentCostStrategy _inner;
    private const decimal ExtraMonthlyCost = 200m;

    public DependentOverFiftyDecorator(IDependentCostStrategy inner)
    {
        _inner = inner;
    }

    public decimal CalculateAnnualCost(GetEmployeeDto employee)
    {
        var baseCost = _inner.CalculateAnnualCost(employee);

        int overFiftyCount = employee.Dependents.Count(d =>
        {
            int age = CalculateAge(d.DateOfBirth);
            return age > 50;
        });

        var extraAnnual = overFiftyCount * ExtraMonthlyCost * 12;
        return baseCost + extraAnnual;
    }

    private int CalculateAge(DateTime dob)
    {
        var today = DateTime.Today;
        int age = today.Year - dob.Year;
        if (dob > today.AddYears(-age)) age--;
        return age;
    }
}
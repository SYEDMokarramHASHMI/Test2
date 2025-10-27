using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Dtos.Employee;

namespace Api.Services.Strategies;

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
        return Math.Round(cost, 2);
    }
}
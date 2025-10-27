using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Dtos.Employee;

namespace Api.Services.Strategies;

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
        return Math.Round(baseCost + extraAnnual, 2);
    }

    private int CalculateAge(DateTime dob)
    {
        var today = DateTime.Today;
        int age = today.Year - dob.Year;
        if (dob > today.AddYears(-age)) age--;
        return age;
    }
}
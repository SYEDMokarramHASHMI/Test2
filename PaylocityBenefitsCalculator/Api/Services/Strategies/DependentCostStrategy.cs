using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Dtos.Employee;

namespace Api.Services.Strategies;

public class DependentCostStrategy : IDependentCostStrategy
{
    private static readonly decimal MonthlyDependentCost = 600m;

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

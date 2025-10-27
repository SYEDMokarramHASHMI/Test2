using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Dtos.Employee;

namespace Api.Services.Strategies;

public class BaseEmployeeCostStrategy : IEmployeeCostStrategy
{
    private const decimal MonthlyEmployeeCost = 1000m;

    public decimal CalculateAnnualCost(GetEmployeeDto employee)
    {
        return MonthlyEmployeeCost * 12;
    }
}


using System;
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
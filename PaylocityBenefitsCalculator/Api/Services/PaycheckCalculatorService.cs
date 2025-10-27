using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Dtos.Employee;
using Api.Services.Strategies;

namespace Api.Services
{
    public interface PaycheckCalculatorService
    {
        GetPaycheckDto Calculate(int id);
    }

    public class PaycheckCalculatorServiceImpl : PaycheckCalculatorService
    {
        private readonly IEmployeeCostStrategy _employeeStrategy;
        private readonly IDependentCostStrategy _dependentStrategy;
        private readonly IEmployeeService employeeService;
        private const int PaychecksPerYear = 26;

        public PaycheckCalculatorServiceImpl(
            IEmployeeCostStrategy employeeStrategy,
            IDependentCostStrategy dependentStrategy,
            IEmployeeService employeeService)
        {
            _employeeStrategy = employeeStrategy;
            _dependentStrategy = dependentStrategy;
            this.employeeService = employeeService;
        }

        public GetPaycheckDto Calculate(int employeeId)
        {
            var employee = employeeService.Get(employeeId);
            var employeeCostPerYear = _employeeStrategy.CalculateAnnualCost(employee);
            var dependentsCostPerYear = _dependentStrategy.CalculateAnnualCost(employee);

            var annualBenefitCost = Math.Round(employeeCostPerYear + dependentsCostPerYear, 2);

            var grossPerPaycheck = Math.Round(employee.Salary / PaychecksPerYear, 2);
            var deductionPerPaycheck = Math.Round(annualBenefitCost / PaychecksPerYear, 2);
            var netPerPaycheck = Math.Round(grossPerPaycheck - deductionPerPaycheck, 2);

            return new GetPaycheckDto
            {
                EmployeeId = employee.Id,
                EmployeeName = $"{employee.FirstName} {employee.LastName}",
                AnnualBenefitCost = annualBenefitCost,
                GrossPerPaycheck = grossPerPaycheck,
                DeductionPerPaycheck = deductionPerPaycheck,
                NetPerPaycheck = netPerPaycheck,
            };
        }
    }
}
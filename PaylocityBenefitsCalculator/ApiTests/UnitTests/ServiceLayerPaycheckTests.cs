using System;
using System.Collections.Generic;
using Api.Dtos.Employee;
using Api.Services;
using Api.Services.Strategies;
using Xunit;

namespace ApiTests.UnitTests
{
    public class ServiceLayerPaycheckTests
    {
        [Fact]
        public void Calculate_WithMockedEmployeeId1_ReturnsExpectedValues()
        {
            // Arrange - create fakes for the dependencies
            var fakeEmployeeService = new FakeEmployeeService();
            var fakeEmployeeStrategy = new FakeEmployeeCostStrategy();
            var fakeDependentStrategy = new FakeDependentCostStrategy();

            var calculator = new PaycheckCalculatorServiceImpl(
                fakeEmployeeStrategy,
                fakeDependentStrategy,
                fakeEmployeeService
            );

            // Act
            var result = calculator.Calculate(1);

            // Expected values based on the fake strategies and seeded salary
            var expectedEmployee = fakeEmployeeService.Get(1);
            decimal expectedAnnualBenefit = fakeEmployeeStrategy.CalculateAnnualCost(expectedEmployee)
                                        + fakeDependentStrategy.CalculateAnnualCost(expectedEmployee);

            decimal expectedGrossPerPaycheck = Math.Round(expectedEmployee.Salary / 26, 2);
            decimal expectedDeductionPerPaycheck = Math.Round(expectedAnnualBenefit / 26, 2);
            decimal expectedNetPerPaycheck = Math.Round(expectedGrossPerPaycheck - expectedDeductionPerPaycheck, 2);

            // Assert
            Assert.Equal(1, result.EmployeeId);
            Assert.Equal($"{expectedEmployee.FirstName} {expectedEmployee.LastName}", result.EmployeeName);
            Assert.Equal(expectedAnnualBenefit, result.AnnualBenefitCost);
            Assert.Equal(expectedGrossPerPaycheck, result.GrossPerPaycheck);
            Assert.Equal(expectedDeductionPerPaycheck, result.DeductionPerPaycheck);
            Assert.Equal(expectedNetPerPaycheck, result.NetPerPaycheck);
        }

        // Simple fake EmployeeService that returns a known employee for id=1.
        private class FakeEmployeeService : EmployeeService
        {
            public List<GetEmployeeDto> GetAll()
            {
                return new List<GetEmployeeDto> { Get(1) };
            }

            public GetEmployeeDto Get(int id)
            {
                if (id != 1) return null!;

                return new GetEmployeeDto
                {
                    Id = 1,
                    FirstName = "LeBron",
                    LastName = "James",
                    Salary = 75420.99m,
                    DateOfBirth = new DateTime(1984, 12, 30),
                    Dependents = new List<Api.Dtos.Dependent.GetDependentDto>()
                };
            }
        }

        // Fake strategy implementations that return deterministic costs.
        private class FakeEmployeeCostStrategy : IEmployeeCostStrategy
        {
            public decimal CalculateAnnualCost(GetEmployeeDto employee)
            {
                // deterministic base employee benefit cost
                return 1000m;
            }
        }

        private class FakeDependentCostStrategy : IDependentCostStrategy
        {
            public decimal CalculateAnnualCost(GetEmployeeDto employee)
            {
                // deterministic dependent cost (employee has no dependents in this fake)
                return 500m;
            }
        }
    }
}

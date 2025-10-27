using System;
using System.Collections.Generic;
using Api.Dtos.Dependent;
using Api.Dtos.Employee;
using Api.Models;
using Api.Services;
using Api.Services.Strategies;
using Moq;
using Xunit;

namespace ApiTests.UnitTests
{
    public class ServiceLayerPaycheckTests
    {

        public ServiceLayerPaycheckTests()
        {

        }

        [Fact]
        public void Calculate_WithMockedEmployeeId1_ReturnsExpectedValues()
        {
            GetEmployeeDto _testEmployee = new GetEmployeeDto
            {
                Id = 1,
                FirstName = "LeBron",
                LastName = "James",
                Salary = 75420.99m,
                DateOfBirth = new DateTime(1984, 12, 30),
                Dependents = new List<Api.Dtos.Dependent.GetDependentDto>()
            };
            decimal _employeeCost = 1000m;
            decimal _dependentCost = 500m;

            Mock<IEmployeeService> _mockEmployeeService = new Mock<IEmployeeService>(); ;
            _mockEmployeeService.Setup(s => s.Get(1)).Returns(_testEmployee);

            Mock<IEmployeeCostStrategy> _mockEmployeeStrategy = new Mock<IEmployeeCostStrategy>();
            _mockEmployeeStrategy.Setup(s => s.CalculateAnnualCost(It.IsAny<GetEmployeeDto>()))
                               .Returns(_employeeCost);
            Mock<IDependentCostStrategy> _mockDependentStrategy = new Mock<IDependentCostStrategy>();
            _mockDependentStrategy.Setup(s => s.CalculateAnnualCost(It.IsAny<GetEmployeeDto>()))
                                .Returns(_dependentCost); ;

            // Arrange
            var calculator = new PaycheckCalculatorServiceImpl(
                _mockEmployeeStrategy.Object,
                _mockDependentStrategy.Object,
                _mockEmployeeService.Object
            );

            // Act
            var result = calculator.Calculate(1);

            // Calculate expected values
            decimal expectedAnnualBenefit = _employeeCost + _dependentCost;
            decimal expectedGrossPerPaycheck = Math.Round(_testEmployee.Salary / 26, 2);
            decimal expectedDeductionPerPaycheck = Math.Round(expectedAnnualBenefit / 26, 2);
            decimal expectedNetPerPaycheck = Math.Round(expectedGrossPerPaycheck - expectedDeductionPerPaycheck, 2);

            // Assert
            Assert.Equal(1, result.EmployeeId);
            Assert.Equal($"{_testEmployee.FirstName} {_testEmployee.LastName}", result.EmployeeName);
            Assert.Equal(expectedAnnualBenefit, result.AnnualBenefitCost);
            Assert.Equal(expectedGrossPerPaycheck, result.GrossPerPaycheck);
            Assert.Equal(expectedDeductionPerPaycheck, result.DeductionPerPaycheck);
            Assert.Equal(expectedNetPerPaycheck, result.NetPerPaycheck);

            // Verify mock interactions
            _mockEmployeeService.Verify(s => s.Get(1), Times.Once);
            _mockEmployeeStrategy.Verify(s => s.CalculateAnnualCost(It.Is<GetEmployeeDto>(e => e.Id == 1)), Times.Once);
            _mockDependentStrategy.Verify(s => s.CalculateAnnualCost(It.Is<GetEmployeeDto>(e => e.Id == 1)), Times.Once);
        }

        [Fact]
        public void Calculate_Verify_With_Dependents_ReturnsExpectedValues()
        {
            int employeeId = 2;
            GetEmployeeDto _testEmployee = new GetEmployeeDto()
            {
                Id = employeeId,
                FirstName = "Ja",
                LastName = "Morant",
                Salary = 92365.22m,
                DateOfBirth = new DateTime(1999, 8, 10),
                Dependents = new List<GetDependentDto>
                    {
                        new()
                        {
                            Id = 1,
                            FirstName = "Spouse",
                            LastName = "Morant",
                            Relationship = Relationship.Spouse,
                            DateOfBirth = new DateTime(1998, 3, 3)
                        },
                        new()
                        {
                            Id = 2,
                            FirstName = "Child1",
                            LastName = "Morant",
                            Relationship = Relationship.Child,
                            DateOfBirth = new DateTime(2020, 6, 23)
                        },
                        new()
                        {
                            Id = 3,
                            FirstName = "Child2",
                            LastName = "Morant",
                            Relationship = Relationship.Child,
                            DateOfBirth = new DateTime(2021, 5, 18)
                        }
                    }
            };
            decimal _employeeCost = 1000m;
            decimal _dependentCost = 500m;

            Mock<IEmployeeService> _mockEmployeeService = new Mock<IEmployeeService>(); ;
            _mockEmployeeService.Setup(s => s.Get(employeeId)).Returns(_testEmployee);

            Mock<IEmployeeCostStrategy> _mockEmployeeStrategy = new Mock<IEmployeeCostStrategy>();
            _mockEmployeeStrategy.Setup(s => s.CalculateAnnualCost(It.IsAny<GetEmployeeDto>()))
                               .Returns(_employeeCost);
            Mock<IDependentCostStrategy> _mockDependentStrategy = new Mock<IDependentCostStrategy>();
            _mockDependentStrategy.Setup(s => s.CalculateAnnualCost(It.IsAny<GetEmployeeDto>()))
                                .Returns(_dependentCost); ;

            // Arrange
            var calculator = new PaycheckCalculatorServiceImpl(
                _mockEmployeeStrategy.Object,
                _mockDependentStrategy.Object,
                _mockEmployeeService.Object
            );

            // Act
            var result = calculator.Calculate(employeeId);

            // Calculate expected values
            decimal expectedAnnualBenefit = _employeeCost + _dependentCost;
            decimal expectedGrossPerPaycheck = Math.Round(_testEmployee.Salary / 26, 2);
            decimal expectedDeductionPerPaycheck = Math.Round(expectedAnnualBenefit / 26, 2);
            decimal expectedNetPerPaycheck = Math.Round(expectedGrossPerPaycheck - expectedDeductionPerPaycheck, 2);

            // Assert
            Assert.Equal(1, result.EmployeeId);
            Assert.Equal($"{_testEmployee.FirstName} {_testEmployee.LastName}", result.EmployeeName);
            Assert.Equal(expectedAnnualBenefit, result.AnnualBenefitCost);
            Assert.Equal(expectedGrossPerPaycheck, result.GrossPerPaycheck);
            Assert.Equal(expectedDeductionPerPaycheck, result.DeductionPerPaycheck);
            Assert.Equal(expectedNetPerPaycheck, result.NetPerPaycheck);

            // Verify mock interactions
            _mockEmployeeService.Verify(s => s.Get(1), Times.Once);
            _mockEmployeeStrategy.Verify(s => s.CalculateAnnualCost(It.Is<GetEmployeeDto>(e => e.Id == employeeId)), Times.Once);
            _mockDependentStrategy.Verify(s => s.CalculateAnnualCost(It.Is<GetEmployeeDto>(e => e.Id == employeeId)), Times.Once);
        }

    }
}

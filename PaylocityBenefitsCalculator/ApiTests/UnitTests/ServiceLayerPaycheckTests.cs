using System;
using System.Collections.Generic;
using Api.Dtos.Dependent;
using Api.Dtos.Employee;
using Api.Models;
using Api.Services;
using Api.Services.Strategies;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace ApiTests.UnitTests
{
    public class ServiceLayerPaycheckTests
    {
        public ServiceLayerPaycheckTests()
        {
        }

        private PaycheckCalculatorServiceImpl SetupPaycheckCalculatorService(IEmployeeService employeeService)
        {
            var baseEmployeeStrategy = new BaseEmployeeCostStrategy();
            var employeeStrategy = new HighEarnerCostDecorator(baseEmployeeStrategy);
            var baseDependentStrategy = new DependentCostStrategy();
            var dependentStrategy = new DependentOverFiftyDecorator(baseDependentStrategy);

            return new PaycheckCalculatorServiceImpl(employeeStrategy, dependentStrategy, employeeService);
        }

        [Fact]
        public void Calculate_WithMockedEmployeeId1_ReturnsExpectedValues()
        {
            var employeeServiceMock = new Mock<IEmployeeService>();
            int employeeId = 1;
            GetEmployeeDto _testEmployee = new GetEmployeeDto
            {
                Id = employeeId,
                FirstName = "LeBron",
                LastName = "James",
                Salary = 75420.99m,
                DateOfBirth = new DateTime(1984, 12, 30),
                Dependents = new List<Api.Dtos.Dependent.GetDependentDto>()
            };
            employeeServiceMock.Setup(s => s.Get(employeeId)).Returns(_testEmployee);

            // Arrange: mock IServiceProvider
            var serviceProviderMock = new Mock<IServiceProvider>();
            serviceProviderMock
                .Setup(sp => sp.GetService(typeof(IEmployeeService)))
                .Returns(employeeServiceMock.Object);

            // Act
            var calculator = this.SetupPaycheckCalculatorService(employeeServiceMock.Object);

            decimal _employeeCost = 12000m;
            decimal _dependentCost = 0;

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
            employeeServiceMock.Verify(s => s.Get(employeeId), Times.Once);
            //baseEmployeeStrategyMock.Verify(s => s.CalculateAnnualCost(It.Is<GetEmployeeDto>(e => e.Id == 1)), Times.Once);
            //baseDependentStrategyMock.Verify(s => s.CalculateAnnualCost(It.Is<GetEmployeeDto>(e => e.Id == 1)), Times.Once);
        }

        [Fact]
        public void Calculate_Verify_With_Dependents_ReturnsExpectedValues()
        {
            var employeeServiceMock = new Mock<IEmployeeService>();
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

            employeeServiceMock.Setup(s => s.Get(employeeId)).Returns(_testEmployee);

            var serviceProviderMock = new Mock<IServiceProvider>();
            serviceProviderMock
                .Setup(sp => sp.GetService(typeof(IEmployeeService)))
                .Returns(employeeServiceMock.Object);

            // Act
            var calculator = this.SetupPaycheckCalculatorService(employeeServiceMock.Object);

            decimal _employeeCost = 12000m + 1847.30m;
            decimal _dependentCost = 21600m;

            // Act
            var result = calculator.Calculate(employeeId);

            // Calculate expected values
            decimal expectedAnnualBenefit = _employeeCost + _dependentCost;
            decimal expectedGrossPerPaycheck = Math.Round(_testEmployee.Salary / 26, 2);
            decimal expectedDeductionPerPaycheck = Math.Round(expectedAnnualBenefit / 26, 2);
            decimal expectedNetPerPaycheck = Math.Round(expectedGrossPerPaycheck - expectedDeductionPerPaycheck, 2);

            // Assert
            Assert.Equal(employeeId, result.EmployeeId);
            Assert.Equal($"{_testEmployee.FirstName} {_testEmployee.LastName}", result.EmployeeName);
            Assert.Equal(expectedAnnualBenefit, result.AnnualBenefitCost);
            Assert.Equal(expectedGrossPerPaycheck, result.GrossPerPaycheck);
            Assert.Equal(expectedDeductionPerPaycheck, result.DeductionPerPaycheck);
            Assert.Equal(expectedNetPerPaycheck, result.NetPerPaycheck);

            // Verify mock interactions
            employeeServiceMock.Verify(s => s.Get(employeeId), Times.Once);
            //_mockEmployeeStrategy.Verify(s => s.CalculateAnnualCost(It.Is<GetEmployeeDto>(e => e.Id == employeeId)), Times.Once);
            //_mockDependentStrategy.Verify(s => s.CalculateAnnualCost(It.Is<GetEmployeeDto>(e => e.Id == employeeId)), Times.Once);
        }

        [Fact]
        public void Calculate_Verify_With_DependentsOver50_ReturnsExpectedValues()
        {

            var employeeServiceMock = new Mock<IEmployeeService>();

            int employeeId = 3;
            GetEmployeeDto _testEmployee = new GetEmployeeDto()
            {
                Id = 3,
                FirstName = "Michael",
                LastName = "Jordan",
                Salary = 143211.12m,
                DateOfBirth = new DateTime(1963, 2, 17),
                Dependents = new List<GetDependentDto>
                {
                    new()
                    {
                        Id = 4,
                        FirstName = "DP",
                        LastName = "Jordan",
                        Relationship = Relationship.DomesticPartner,
                        DateOfBirth = new DateTime(1974, 1, 2)
                    }
                }
            };

            employeeServiceMock.Setup(s => s.Get(employeeId)).Returns(_testEmployee);

            var serviceProviderMock = new Mock<IServiceProvider>();
            serviceProviderMock
                .Setup(sp => sp.GetService(typeof(IEmployeeService)))
                .Returns(employeeServiceMock.Object);

            // Act
            var calculator = this.SetupPaycheckCalculatorService(employeeServiceMock.Object);

            decimal _employeeCost = 12000m + 2864.22m;
            decimal _dependentCost = 7200m + 2400m;

            // Act
            var result = calculator.Calculate(employeeId);

            // Calculate expected values
            decimal expectedAnnualBenefit = _employeeCost + _dependentCost;
            decimal expectedGrossPerPaycheck = Math.Round(_testEmployee.Salary / 26, 2);
            decimal expectedDeductionPerPaycheck = Math.Round(expectedAnnualBenefit / 26, 2);
            decimal expectedNetPerPaycheck = Math.Round(expectedGrossPerPaycheck - expectedDeductionPerPaycheck, 2);

            // Assert
            Assert.Equal(employeeId, result.EmployeeId);
            Assert.Equal($"{_testEmployee.FirstName} {_testEmployee.LastName}", result.EmployeeName);
            Assert.Equal(expectedAnnualBenefit, result.AnnualBenefitCost);
            Assert.Equal(expectedGrossPerPaycheck, result.GrossPerPaycheck);
            Assert.Equal(expectedDeductionPerPaycheck, result.DeductionPerPaycheck);
            Assert.Equal(expectedNetPerPaycheck, result.NetPerPaycheck);

            // Verify mock interactions
            employeeServiceMock.Verify(s => s.Get(employeeId), Times.Once);
            //_mockEmployeeStrategy.Verify(s => s.CalculateAnnualCost(It.Is<GetEmployeeDto>(e => e.Id == employeeId)), Times.Once);
            //_mockDependentStrategy.Verify(s => s.CalculateAnnualCost(It.Is<GetEmployeeDto>(e => e.Id == employeeId)), Times.Once);
        }

    }
}

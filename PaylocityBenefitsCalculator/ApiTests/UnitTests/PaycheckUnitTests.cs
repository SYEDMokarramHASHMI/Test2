using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Services;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace ApiTests.UnitTests;



public class PaycheckUnitTests
{
    private readonly PaycheckCalculatorService paycheckCalculatorService;

    public PaycheckUnitTests(IServiceProvider serviceProvider)
    {
        this.paycheckCalculatorService = serviceProvider.GetRequiredService<PaycheckCalculatorService>();
    }

    [Fact]
    public void VerifyPayCheckCalculation()
    {
        int employeeId = 1;
        var actualPaycheckAmount = paycheckCalculatorService.Calculate( employeeId);

        // Assert
        //Assert.Equal(expectedPaycheckAmount, actualPaycheckAmount);
    }
}

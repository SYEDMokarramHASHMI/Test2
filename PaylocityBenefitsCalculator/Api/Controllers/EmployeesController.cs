using Api.Dtos.Dependent;
using Api.Dtos.Employee;
using Api.Models;
using Api.Services;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly EmployeeService employeeService;
    private readonly PaycheckCalculatorService paycheckCalculator;

    public EmployeesController(EmployeeService employeeService, PaycheckCalculatorService paycheckCalculator)
    {
        this.employeeService = employeeService;
        this.paycheckCalculator = paycheckCalculator;
    }   


    [SwaggerOperation(Summary = "Get employee by id")]
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<GetEmployeeDto>>> Get(int id)
    {
        var employee = employeeService.Get(id);
        if(employee == null)
        {
            return NotFound(new ApiResponse<GetEmployeeDto>
            {
                Data = null,
                Success = false,
                Message = "Employee not found"
            });
        }
        var result = new ApiResponse<GetEmployeeDto>
        {
            Data = employee,
            Success = true
        };

        return result;
    }

    [SwaggerOperation(Summary = "Get all employees")]
    [HttpGet("")]
    public async Task<ActionResult<ApiResponse<List<GetEmployeeDto>>>> GetAll()
    {
        //task: use a more realistic production approach
        var employees = employeeService.GetAll();
        var result = new ApiResponse<List<GetEmployeeDto>>
        {
            Data = employees,
            Success = true
        };

        return result;
    }

    [SwaggerOperation(Summary = "Get employee PayCheck Details")]
    [HttpGet("{id}/paycheck")]
    public async Task<ActionResult<ApiResponse<GetPaycheckDto>>> GetPayCheckDetails(int employeeId)
    {
        var paycheckDetails = this.paycheckCalculator.Calculate(employeeId);
        var result = new ApiResponse<GetPaycheckDto>
        {
            Data = paycheckDetails,
            Success = true
        };
        return result;
    }
}

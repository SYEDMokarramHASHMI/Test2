using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Dtos.Dependent;
using Api.Models;

namespace Api.Services
{
    public interface IDependentService
    {
        GetDependentDto Get(int id);
        
        List<GetDependentDto> GetAll();

    }

    public class DependentServiceImpl : IDependentService
    {
        private readonly IEmployeeService _employeeService;
        public DependentServiceImpl(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        // Implementation details would go here
        public GetDependentDto Get(int id)
        {
            var depdents = this.GetAll();
            return depdents.FirstOrDefault(d => d.Id == id);
        }

        public List<GetDependentDto> GetAll()
        {
            var employees = _employeeService.GetAll();
            var allDependents = employees
            .Where(e => e.Dependents != null && e.Dependents.Any())
            .SelectMany(e => e.Dependents.Select(d => new GetDependentDto
            {
                Id = d.Id,
                FirstName = d.FirstName,
                LastName = d.LastName,
                DateOfBirth = d.DateOfBirth,
                Relationship = d.Relationship,
            }))
            .ToList();
            return allDependents;
        }
    }
}
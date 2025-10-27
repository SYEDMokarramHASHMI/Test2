using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Dtos.Dependent;
using Api.Dtos.Employee;
using Api.Models;

namespace Api.Services
{
    public interface IEmployeeService
    {
        List<GetEmployeeDto> GetAll();

        GetEmployeeDto Get(int id);
    }


    public class EmployeeServiceImpl : IEmployeeService
    {
        private List<Employee> _employees;
        private readonly IEmployeeMapper employeeMapper;

        public EmployeeServiceImpl(IEmployeeMapper employeeMapper)
        {
            this.employeeMapper = employeeMapper;
            _employees = EmployeeSeeder.Seed();
        }

        public GetEmployeeDto Get(int id)
        {
            return this.employeeMapper.map( this._employees.FirstOrDefault(e => e.Id == id) );
        }

        public List<GetEmployeeDto> GetAll()
        {
            return this.employeeMapper.map(this._employees);
        }
    }

    public interface IEmployeeMapper
    {
        GetEmployeeDto map(Employee employee);
        List<GetEmployeeDto> map(List<Employee> employees);
    }

    public class EmployeeMapperImpl : IEmployeeMapper
    {
        public GetEmployeeDto map(Employee employee)
        {
            if(employee == null)
            {
                return null;
            }
            return new GetEmployeeDto
            {
                Id = employee.Id,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Salary = employee.Salary,
                DateOfBirth = employee.DateOfBirth,
                Dependents = this.mapDependents(employee.Dependents)
            };
        }

        public List<GetEmployeeDto> map(List<Employee> employees)
        {
            List<GetEmployeeDto> dtos = new List<GetEmployeeDto>();
            foreach (var employee in employees)
            {
                dtos.Add(map(employee));
            }
            return dtos;
        }

        private GetDependentDto mapDependents(Dependent dependent)
        {
            if (dependent == null)
            {
                return null;
            }
            return new GetDependentDto
            {
                Id = dependent.Id,
                FirstName = dependent.FirstName,
                LastName = dependent.LastName,
                Relationship = dependent.Relationship,
                DateOfBirth = dependent.DateOfBirth
            };
        }
        
        private List<GetDependentDto> mapDependents(ICollection<Dependent> dependents)
        {
            List<GetDependentDto> dtos = new List<GetDependentDto>();
            foreach (var dependent in dependents)
            {
                dtos.Add(mapDependents(dependent));
            }
            return dtos;
        }
    }

    internal class EmployeeSeeder
    {
        public static List<Employee> Seed()
        {
            var employees = new List<Employee>
                {
                    new()
                    {
                        Id = 1,
                        FirstName = "LeBron",
                        LastName = "James",
                        Salary = 75420.99m,
                        DateOfBirth = new DateTime(1984, 12, 30)
                    },
                    new()
                    {
                        Id = 2,
                        FirstName = "Ja",
                        LastName = "Morant",
                        Salary = 92365.22m,
                        DateOfBirth = new DateTime(1999, 8, 10),
                        Dependents = new List<Dependent>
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
                    },
                    new()
                    {
                        Id = 3,
                        FirstName = "Michael",
                        LastName = "Jordan",
                        Salary = 143211.12m,
                        DateOfBirth = new DateTime(1963, 2, 17),
                        Dependents = new List<Dependent>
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
                    }
                };

            return employees;
        }
    }
}
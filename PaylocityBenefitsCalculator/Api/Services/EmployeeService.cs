using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Dtos.Dependent;
using Api.Dtos.Employee;
using Api.Models;

namespace Api.Services
{
    public interface EmployeeService
    {
        List<GetEmployeeDto> GetAll();

        GetEmployeeDto Get(int id);
    }


    public class EmployeeServiceImpl : EmployeeService
    {
        private List<GetEmployeeDto> _employees;

        public EmployeeServiceImpl()
        {
            _employees = EmployeeSeeder.Seed();
        }

        public GetEmployeeDto Get(int id)
        {
            return this._employees.FirstOrDefault(e => e.Id == id);
        }

        public List<GetEmployeeDto> GetAll()
        {
            return this._employees;
        }
    }

    internal class EmployeeSeeder
    {
        public static List<GetEmployeeDto> Seed()
        {
             var employees = new List<GetEmployeeDto>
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
                    },
                    new()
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
                    }
                };

            return employees;
        }
    }
}
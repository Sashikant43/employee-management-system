using EMS.Application.DTOs;
using EMS.Application.Interfaces;
using EMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMS.Application.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }
        public async Task<List<EmployeeDto>> GetAllEmployeesAsync()
        {
            var employees = await _employeeRepository.GetAllEmployeesAsync();
            return employees.Select(e => new EmployeeDto
            {
                EmployeeId = e.EmployeeId,
                FirstName = e.FirstName,
                LastName = e.LastName,
                Email = e.Email
            }).ToList();
        }

        public async Task<EmployeeDto?> GetEmployeeByIdAsync(int id)
        {
            var employee = await _employeeRepository.GetEmployeeByIdAsync(id);
            if (employee == null)
            {
                return null;
            }
            return new EmployeeDto
            {
                EmployeeId = employee.EmployeeId,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email
            };
        }

        public async Task<EmployeeDto> AddEmployeeAsync(CreateEmployeeDto employee)
        {
            var newEmployee = new Employee
            {
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email
            };
            var addedEmployee = await _employeeRepository.AddEmployeeAsync(newEmployee);
            return new EmployeeDto
            {
                EmployeeId = addedEmployee.EmployeeId,
                FirstName = addedEmployee.FirstName,
                LastName = addedEmployee.LastName,
                Email = addedEmployee.Email
            };
        }

        public async Task<EmployeeDto> UpdateEmployeeAsync(UpdateEmployeeDto updateEmployeeDto)
        {
            var existingEmployee = await _employeeRepository.GetEmployeeByIdAsync(updateEmployeeDto.EmployeeId);
            if (existingEmployee == null)
            {
                throw new Exception("Employee not found");
            }
            existingEmployee.FirstName = updateEmployeeDto.FirstName;
            existingEmployee.LastName = updateEmployeeDto.LastName;
            existingEmployee.Email = updateEmployeeDto.Email;
            var updatedEmployee = await _employeeRepository.UpdateEmployeeAsync(existingEmployee);
            return new EmployeeDto
            {
                EmployeeId = updatedEmployee.EmployeeId,
                FirstName = updatedEmployee.FirstName,
                LastName = updatedEmployee.LastName,
                Email = updatedEmployee.Email
            };
        }
        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            return await _employeeRepository.DeleteEmployeeAsync(id);
        }
    }
}

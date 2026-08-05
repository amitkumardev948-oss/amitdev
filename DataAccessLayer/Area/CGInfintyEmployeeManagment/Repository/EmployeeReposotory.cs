using DataAccessLayer.Area.CGInfintyEmployeeManagment.Interface;
using DataAccessLayer.Custom;
using DataAccessLayer.DAL.ApplicationDbContext;
using DataAccessLayer.DAL.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Area.CGInfintyEmployeeManagment.Repository
{
    public class EmployeeReposotory : IEmployeeReposotory
    {
        private readonly ApplicationDbContext _context;
        public EmployeeReposotory(ApplicationDbContext context)
        {
            _context=context;   
        }
        public async Task<List<EmployeeCustom>> GetEmployeeList()
        {
            var employees =  _context.Employees.ToList();

            var employeeList = employees.GroupBy(e=>e.EmpName.ToLower()).Select(employee => new EmployeeCustom
            {
                Id = employee.First().Id,
                EmpName = employee.First().EmpName,
                Email = employee.First().Email,
                Mobile = employee.First().Mobile
            }).ToList();

            return employeeList;
        }
        public async Task<EmployeeDto> GetEmployeeByid(int id)
        {
            var editRec = await _context.Employees.FirstOrDefaultAsync(e => e.Id == id);
            return editRec;
        }

        public async Task<long> AddEmployee(EmployeeDto custom)
        {
            var employee = new EmployeeDto
            {
                EmpName = custom.EmpName,
                Email = custom.Email,
                Mobile = custom.Mobile
            };

            await _context.Employees.AddAsync(employee);
            _context.SaveChanges();
            return employee.Id;
        }

        public async Task<long> UpdateEmployee(EmployeeDto custom)
        {
            var employee = new EmployeeDto
            {
                Id=custom.Id,
                EmpName = custom.EmpName,
                Email = custom.Email,
                Mobile = custom.Mobile
            };

            _context.Employees.Update(employee);
            _context.SaveChanges();
            return employee.Id;
        }
       


        public async Task<bool> DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
                return false;

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}

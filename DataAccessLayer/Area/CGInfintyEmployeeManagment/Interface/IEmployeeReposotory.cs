using DataAccessLayer.Custom;
using DataAccessLayer.DAL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Area.CGInfintyEmployeeManagment.Interface
{
    public interface IEmployeeReposotory
    {
        Task<List<EmployeeCustom>> GetEmployeeList();
        Task<long> AddEmployee(EmployeeDto custom);
        Task<long> UpdateEmployee(EmployeeDto custom);
        Task<EmployeeDto> GetEmployeeByid(int id);
        Task<bool> DeleteEmployee(int id);

    }
}

using DataAccessLayer.Area.CGInfintyEmployeeManagment.Interface;
using DataAccessLayer.Custom;
using DataAccessLayer.DAL.Model;
using Microsoft.AspNetCore.Mvc;

namespace DemoApplication.Controllers
{
    public class EmployeeManagmentController : Controller
    {
        private readonly IEmployeeReposotory _employeeReposotory;
        private readonly ILoggerFactory _loggerFactory;
        public EmployeeManagmentController(IEmployeeReposotory employeeReposotory, ILoggerFactory loggerFactory )
        {
            this._employeeReposotory = employeeReposotory;
            _loggerFactory = loggerFactory;
        }
        public async Task<IActionResult> GetEmployeeList()
        {
            try
            {
                var result = await _employeeReposotory.GetEmployeeList();
                return View(result);
            }
            catch (Exception ex)
            {
                _loggerFactory.CreateLogger<EmployeeManagmentController>();
                return View(new List<EmployeeCustom>());
            }
        }

        public IActionResult AddEmployee()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddEmployee(EmployeeDto dto)
        {
            _employeeReposotory.AddEmployee(dto);
            return RedirectToAction(nameof(GetEmployeeList));
        }

        [HttpGet]
        public async Task<IActionResult> EditEmployeeById(int id)
        {
            var employee = await _employeeReposotory.GetEmployeeByid(id);
            return View(employee);
        }

        [HttpPost]
        public IActionResult UpdateEmployee(EmployeeDto dto)
        {
            _employeeReposotory.UpdateEmployee(dto);
            return RedirectToAction(nameof(GetEmployeeList));
        }

        [HttpGet]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var result = await _employeeReposotory.DeleteEmployee(id);

            if (result)
            {
                return RedirectToAction(nameof(GetEmployeeList));
            }

            return RedirectToAction(nameof(GetEmployeeList));
        }
    }
}

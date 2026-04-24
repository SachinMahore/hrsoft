using HRSoft.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace HRSoft.Controllers
{
    public class PayrollController : Controller
    {
        esankal1_erpEntities db = new esankal1_erpEntities();

        public JsonResult Generate(int empId)
        {
            var emp = db.Employees.Find(empId);

            var payroll = new Payroll
            {
                EmployeeId = empId,
                Month = DateTime.Now.Month,
                Year = DateTime.Now.Year,
                Basic = emp.Salary,
                HRA = emp.Salary * 0.2m,
                Deductions = emp.Salary * 0.05m
            };

            db.Payrolls.Add(payroll);
            db.SaveChanges();

            return Json(payroll, JsonRequestBehavior.AllowGet);
        }
    }
}
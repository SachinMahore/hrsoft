using HRSoft.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace HRSoft.Controllers
{
    public class EmployeeController : Controller
    {
        esankal1_erpEntities db = new esankal1_erpEntities();
        /* =========================
               AUTH CHECK
            ========================= */
        //protected override void OnActionExecuting(ActionExecutingContext filterContext)
        //{
        //    if (Session["User"] == null)
        //    {
        //        filterContext.Result = RedirectToAction("Login", "Account");
        //    }
        //    base.OnActionExecuting(filterContext);
        //}

        /* =========================
           MAIN VIEW
        ========================= */
        public ActionResult Index()
        {
            return View();
        }

        /* =========================
           GET ALL EMPLOYEES
        ========================= */
        public JsonResult GetEmployees()
        {
            var data = (from e in db.Employees
                        join d in db.Departments on e.DepartmentId equals d.DepartmentId
                        join des in db.Designations on e.DesignationId equals des.DesignationId
                        select new
                        {
                            e.EmployeeId,
                            e.FirstName,
                            e.LastName,
                            Department = d.DepartmentName,
                            Designation = des.DesignationName,
                            e.DepartmentId,
                            e.DesignationId,
                            e.Salary
                        }).ToList();

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        /* =========================
           GET BY ID (EDIT)
        ========================= */
        public JsonResult GetById(int id)
        {
            var e = db.Employees.Where(x => x.EmployeeId == id)
                .Select(x => new
                {
                    x.EmployeeId,
                    x.FirstName,
                    x.LastName,
                    x.DepartmentId,
                    x.DesignationId,
                    x.Salary,
                    x.AccountNumber,
                    x.IFSC,
                    x.BankName,
                    x.UPIId
                }).FirstOrDefault();

            return Json(e, JsonRequestBehavior.AllowGet);
        }

        /* =========================
           SAVE (INSERT / UPDATE)
        ========================= */
        [HttpPost]
        public JsonResult Save(Employee model)
        {
            try
            {
                if (model.EmployeeId == 0)
                {
                    db.Employees.Add(new Employee
                    {
                        FirstName = model.FirstName,
                        LastName = model.LastName,
                        DepartmentId = model.DepartmentId,
                        DesignationId = model.DesignationId,
                        Salary = model.Salary,
                        JoiningDate = DateTime.Now,
                        Status = true,
                        BankName = model.BankName,
                        AccountNumber = model.AccountNumber,
                        IFSC = model.IFSC,
                        UPIId=model.UPIId
                });
                }
                else
                {
                    var emp = db.Employees.Find(model.EmployeeId);

                    if (emp == null)
                        return Json(new { success = false, message = "Employee not found" });

                    emp.FirstName = model.FirstName;
                    emp.LastName = model.LastName;
                    emp.DepartmentId = model.DepartmentId;
                    emp.DesignationId = model.DesignationId;
                    emp.Salary = model.Salary;
                    emp.BankName = model.BankName;
                    emp.AccountNumber = model.AccountNumber;
                    emp.IFSC = model.IFSC;
                    emp.UPIId = model.UPIId;

                }

                db.SaveChanges();

                return Json(new { success = true, message = "Saved successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /* =========================
           DELETE
        ========================= */
        public JsonResult Delete(int id)
        {
            try
            {
                var emp = db.Employees.Find(id);

                if (emp == null)
                    return Json(new { success = false, message = "Employee not found" }, JsonRequestBehavior.AllowGet);

                db.Employees.Remove(emp);
                db.SaveChanges();

                return Json(new { success = true, message = "Deleted successfully" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        /* =========================
           DROPDOWN: DEPARTMENTS
        ========================= */
        public JsonResult GetDepartments()
        {
            var data = db.Departments
                .Select(x => new
                {
                    x.DepartmentId,
                    x.DepartmentName
                }).ToList();

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        /* =========================
           DROPDOWN: DESIGNATIONS
        ========================= */
        public JsonResult GetDesignations()
        {
            var data = db.Designations
                .Select(x => new
                {
                    x.DesignationId,
                    x.DesignationName
                }).ToList();

            return Json(data, JsonRequestBehavior.AllowGet);
        }
    }
}
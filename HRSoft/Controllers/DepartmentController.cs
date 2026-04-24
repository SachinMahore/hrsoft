using HRSoft.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace HRSoft.Controllers
{
    public class DepartmentController : Controller
    {
        esankal1_erpEntities db = new esankal1_erpEntities();

        public JsonResult Get()
        {
            var data = db.Departments
                .Where(x => x.IsDeleted == false)
                .Select(x => new
                {
                    x.DepartmentId,
                    x.DepartmentName
                }).ToList();

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetById(int id)
        {
            var d = db.Departments.Find(id);
            return Json(d, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult Save(Department model)
        {
            if (string.IsNullOrEmpty(model.DepartmentName))
                return Json(new { success = false, message = "Required" });
            // ✅ CHECK DUPLICATE
            var exists = db.Departments.Any(x =>
                x.DepartmentName.ToLower() == model.DepartmentName.ToLower() && x.IsDeleted == false);
            if (exists)
                return Json(new { success = false, message = "Department already exists" });

            if (model.DepartmentId == 0)
            {
                db.Departments.Add(new Department
                {
                    DepartmentName = model.DepartmentName,
                    CreatedDate = DateTime.Now,
                    CreatedBy = Session["User"].ToString(),
                    IsDeleted= false
                });
            }
            else
            {
                var d = db.Departments.Find(model.DepartmentId);

                d.DepartmentName = model.DepartmentName;
                d.UpdatedDate = DateTime.Now;
                d.UpdatedBy = Session["User"].ToString();
                d.IsDeleted = model.IsDeleted;
            }

            db.SaveChanges();
            return Json(new { success = true });
        }

        public JsonResult Delete(int id)
        {
            var d = db.Departments.Find(id);

            d.IsDeleted = true;
            d.UpdatedDate = DateTime.Now;
            d.UpdatedBy = Session["User"].ToString();

            db.SaveChanges();

            return Json(new { success = true }, JsonRequestBehavior.AllowGet);
        }
    }
}
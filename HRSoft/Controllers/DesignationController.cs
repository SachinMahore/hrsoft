using HRSoft.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace HRSoft.Controllers
{
    public class DesignationController : Controller
    {
        esankal1_erpEntities db = new esankal1_erpEntities();

        public JsonResult Get()
        {
            var data = db.Designations
                .Where(x => x.IsDeleted == false)
                .Select(x => new
                {
                    x.DesignationId,
                    x.DesignationName
                }).ToList();

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetById(int id)
        {
            var d = db.Designations.Find(id);
            return Json(d, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult Save(Designation model)
        {
            if (string.IsNullOrEmpty(model.DesignationName))
                return Json(new { success = false, message = "Required" });
            // ✅ CHECK DUPLICATE
            var exists = db.Designations.Any(x =>
                x.DesignationName.ToLower() == model.DesignationName.ToLower() && x.IsDeleted == false);
            if (exists)
                return Json(new { success = false, message = "Designation already exists" });

            if (model.DesignationId == 0)
            {
                db.Designations.Add(new Designation
                {
                    DesignationName = model.DesignationName,
                    CreatedDate = DateTime.Now,
                    CreatedBy = Session["User"].ToString(),
                    IsDeleted = false
                });
            }
            else
            {
                var d = db.Designations.Find(model.DesignationId);

                d.DesignationName = model.DesignationName;
                d.UpdatedDate = DateTime.Now;
                d.UpdatedBy = Session["User"].ToString();
                d.IsDeleted = model.IsDeleted;
            }

            db.SaveChanges();
            return Json(new { success = true });
        }

        public JsonResult Delete(int id)
        {
            var d = db.Designations.Find(id);

            d.IsDeleted = true;
            d.UpdatedDate = DateTime.Now;
            d.UpdatedBy = Session["User"].ToString();

            db.SaveChanges();

            return Json(new { success = true }, JsonRequestBehavior.AllowGet);
        }
    }
}
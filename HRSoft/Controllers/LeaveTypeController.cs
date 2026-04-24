using HRSoft.Data;
using System;
using System.Linq;
using System.Web.Mvc;

public class LeaveTypeController : Controller
{
    esankal1_erpEntities db = new esankal1_erpEntities();

    // ================= GET =================
    public JsonResult Get()
    {
        var data = db.LeaveTypes
            //.Where(x => x.IsDeleted == false)
            .Select(x => new
            {
                x.LeaveTypeId,
                x.LeaveName
            })
            .ToList();

        return Json(data, JsonRequestBehavior.AllowGet);
    }

    // ================= SAVE (ADD/EDIT) =================
    [HttpPost]
    public JsonResult Save(LeaveType model)
    {
        if (string.IsNullOrWhiteSpace(model.LeaveName))
            return Json(new { success = false, message = "Name required" });

        // duplicate check
        var exists = db.LeaveTypes
            .FirstOrDefault(x => x.LeaveName == model.LeaveName /*&& x.IsDeleted == false*/);

        if (exists != null && exists.LeaveTypeId != model.LeaveTypeId)
            return Json(new { success = false, message = "Already exists" });

        if (model.LeaveTypeId == 0)
        {
            db.LeaveTypes.Add(model);
        }
        else
        {
            var data = db.LeaveTypes.Find(model.LeaveTypeId);
            data.LeaveName = model.LeaveName;
        }

        db.SaveChanges();

        return Json(new { success = true });
    }

    // ================= DELETE (SOFT) =================
    public JsonResult Delete(int id)
    {
        var data = db.LeaveTypes.Find(id);

        if (data != null)
        {
            //data.IsDeleted = true;
            db.SaveChanges();
        }

        return Json(new { success = true }, JsonRequestBehavior.AllowGet);
    }
    public JsonResult GetByEmployee(int empId)
    {
        int year = DateTime.UtcNow.Year;

        var data = (from lt in db.LeaveTypes
                    join la in db.LeaveAllocations
                    on lt.LeaveTypeId equals la.LeaveTypeId into gj
                    from sub in gj
                        .Where(x => x.EmployeeId == empId && x.Year == year)
                        .DefaultIfEmpty()

                    //where lt.IsDeleted == false

                    select new
                    {
                        lt.LeaveTypeId,
                        lt.LeaveName,
                        lt.Code,
                        lt.Color,
                        Total = sub != null ? sub.TotalLeaves : 0,
                        Used = sub != null ? sub.UsedLeaves : 0
                    }).ToList();

        return Json(data, JsonRequestBehavior.AllowGet);
    }

}
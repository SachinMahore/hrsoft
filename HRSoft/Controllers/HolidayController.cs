using HRSoft.Data;
using System;
using System.Linq;
using System.Web.Mvc;

public class HolidayController : Controller
{
    esankal1_erpEntities db = new esankal1_erpEntities();

    public ActionResult Index()
    {
        return View();
    }

    public JsonResult Get()
    {
        var data = db.Holidays
            .Where(x => x.IsActive == true)
            .Select(x => new {
                x.HolidayId,
                x.HolidayName,
                Date = x.HolidayDate
            }).ToList();

        return Json(data, JsonRequestBehavior.AllowGet);
    }

    [HttpPost]
    public JsonResult Save(Holiday model)
    {
        if (model.HolidayId == 0)
        {
            db.Holidays.Add(model);
        }
        else
        {
            var h = db.Holidays.Find(model.HolidayId);
            h.HolidayName = model.HolidayName;
            h.HolidayDate = model.HolidayDate;
        }

        db.SaveChanges();
        return Json(new { success = true });
    }

    public JsonResult Delete(int id)
    {
        var h = db.Holidays.Find(id);
        h.IsActive = false;
        db.SaveChanges();

        return Json(new { success = true }, JsonRequestBehavior.AllowGet);
    }

    // 🔥 AUTO LOAD YEAR HOLIDAYS
    public JsonResult LoadYear(int year)
    {
        var data = db.Holidays
            .Where(x => x.HolidayDate.Value.Year == year)
            .Select(x => new {
                x.HolidayName,
                x.HolidayDate
            }).ToList();

        return Json(data, JsonRequestBehavior.AllowGet);
    }
}
using HRSoft.Data;
using System;
using System.Linq;
using System.Web.Mvc;

public class DashboardController : Controller
{
    esankal1_erpEntities db = new esankal1_erpEntities();

    public ActionResult Index()
    {
        return View();
    }

    public JsonResult GetSummary()
    {
        var today = DateTime.Today;

        int total = db.Employees.Count();

        int present = db.Attendances.Count(x =>
            x.Date == today && x.Status == "Present");

        int leave = db.Attendances.Count(x =>
            x.Date == today && x.Status == "Leave");

        int holiday = db.Attendances.Count(x =>
            x.Date == today && x.Status == "Holiday");

        int weekoff = db.Attendances.Count(x =>
            x.Date == today && x.Status == "WeekOff");

        int absent = total - present - leave - holiday - weekoff;

        return Json(new
        {
            total,
            present,
            absent,
            leave
        }, JsonRequestBehavior.AllowGet);
    }

    public JsonResult SalaryStats()
    {
        int paid = db.Salaries.Count(x => x.Status == "Paid");
        int unpaid = db.Salaries.Count(x => x.Status == "Unpaid");

        return Json(new { paid, unpaid }, JsonRequestBehavior.AllowGet);
    }

    public JsonResult PendingLeaves()
    {
        var data = (from l in db.LeaveRequests
                    join e in db.Employees on l.EmployeeId equals e.EmployeeId
                    where l.Status == "Pending"
                    select new
                    {
                        Name = e.FirstName + " " + e.LastName,
                        l.FromDate,
                        l.ToDate,
                        l.TotalDays
                    }).Take(5).ToList();

        return Json(data, JsonRequestBehavior.AllowGet);
    }
    public JsonResult AttendanceTrend(int year)
    {
        var data = Enumerable.Range(1, 12).Select(m =>
        {
            var start = new DateTime(year, m, 1);
            var end = start.AddMonths(1).AddDays(-1);

            int present = db.Attendances.Count(a =>
                a.Date >= start && a.Date <= end && a.Status == "Present");

            int absent = db.Attendances.Count(a =>
                a.Date >= start && a.Date <= end && a.Status == "Absent");

            return new
            {
                Month = start.ToString("MMM"),
                Present = present,
                Absent = absent
            };
        });

        return Json(data, JsonRequestBehavior.AllowGet);
    }
    public JsonResult LateToday()
    {
        TimeSpan shiftStart = new TimeSpan(10, 0, 0);
        var today = DateTime.Today;

        var data = (from a in db.Attendances
                    join e in db.Employees on a.EmployeeId equals e.EmployeeId
                    where a.Date == today && a.InTime > shiftStart
                    select new
                    {
                        Name = e.FirstName + " " + e.LastName,
                        InTime = a.InTime
                    }).ToList();

        return Json(data, JsonRequestBehavior.AllowGet);
    }
    public JsonResult SalaryThisMonth()
    {
        int m = DateTime.Now.Month;
        int y = DateTime.Now.Year;

        decimal totalPaid = db.Salaries
            .Where(x => x.Month == m && x.Year == y && x.Status == "Paid")
            .Sum(x => (decimal?)x.NetSalary) ?? 0;

        return Json(new { totalPaid }, JsonRequestBehavior.AllowGet);
    }
    public JsonResult PendingLeaveCount()
    {
        int count = db.LeaveRequests.Count(x => x.Status == "Pending");
        return Json(new { count }, JsonRequestBehavior.AllowGet);
    }
    public JsonResult Holidays()
    {
        var today = DateTime.Today;

        var data = db.Holidays
            .Where(x => x.HolidayDate >= today)   // ✅ ONLY FUTURE
            .OrderBy(x => x.HolidayDate)
            .Select(x => new
            {
                x.HolidayName,
                x.HolidayDate
            })
            .Take(5)   // optional limit
            .ToList();

        return Json(data, JsonRequestBehavior.AllowGet);
    }
}
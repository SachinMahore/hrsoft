using HRSoft.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace HRSoft.Controllers
{
    public class AttendanceController : Controller
    {
        esankal1_erpEntities db = new esankal1_erpEntities();

        public ActionResult Index()
        {
            return View();
        }

        // ================= TODAY =================
        public JsonResult GetToday()
        {
            var today = DateTime.Today;

            var data = (from e in db.Employees
                        join a in db.Attendances.Where(x => x.Date == today)
                        on e.EmployeeId equals a.EmployeeId into gj
                        from sub in gj.DefaultIfEmpty()
                        select new
                        {
                            e.EmployeeId,
                            Name = e.FirstName + " " + e.LastName,
                            CheckIn = sub != null ? sub.InTime : null,
                            CheckOut = sub != null ? sub.OutTime : null
                        }).ToList();

            var result = data.Select(x => new
            {
                x.EmployeeId,
                x.Name,
                CheckIn = x.CheckIn.HasValue ? x.CheckIn.Value.ToString(@"hh\:mm") : "",
                CheckOut = x.CheckOut.HasValue ? x.CheckOut.Value.ToString(@"hh\:mm") : ""
            });

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        // ================= CHECK IN =================
        [HttpPost]
        public JsonResult CheckIn(int id)
        {
            var today = DateTime.Today;

            var att = db.Attendances.FirstOrDefault(x =>
                x.EmployeeId == id && x.Date == today);

            if (att != null && att.InTime != null)
                return Json(new { success = false, message = "Already checked in" });

            if (att == null)
            {
                db.Attendances.Add(new Attendance
                {
                    EmployeeId = id,
                    Date = today,
                    InTime = DateTime.Now.TimeOfDay,
                    Status = "Present"
                });
            }
            else
            {
                att.InTime = DateTime.Now.TimeOfDay;
                att.Status = "Present";
            }

            db.SaveChanges();
            return Json(new { success = true });
        }

        // ================= CHECK OUT =================
        [HttpPost]
        public JsonResult CheckOut(int id)
        {
            var today = DateTime.Today;

            var att = db.Attendances.FirstOrDefault(x =>
                x.EmployeeId == id && x.Date == today);

            if (att == null || att.InTime == null)
                return Json(new { success = false, message = "Check-in first" });

            if (att.OutTime != null)
                return Json(new { success = false, message = "Already checked out" });

            att.OutTime = DateTime.Now.TimeOfDay;
            db.SaveChanges();

            return Json(new { success = true });
        }

        // ================= MONTHLY REPORT =================
        public JsonResult Monthly(int month, int year)
        {
            var start = new DateTime(year, month, 1);
            var end = start.AddMonths(1).AddDays(-1);

            var holidayList = db.Holidays
                .Where(x => x.HolidayDate >= start && x.HolidayDate <= end)
                .Select(x => new
                {
                    x.HolidayDate,
                    x.HolidayName
                })
                .ToList();

            var employees = db.Employees.ToList();

            var result = employees.Select(emp =>
            {
                var attendance = db.Attendances
                    .Where(a => a.EmployeeId == emp.EmployeeId &&
                                a.Date >= start &&
                                a.Date <= end)
                    .ToList();

                int present = attendance.Count(a => a.Status == "Present");

                int leaveDays = db.LeaveRequests
                    .Where(l => l.EmployeeId == emp.EmployeeId &&
                                l.Status == "Approved" &&
                                l.FromDate <= end &&
                                l.ToDate >= start)
                    .ToList()
                    .Sum(l =>
                    {
                        var from = l.FromDate < start ? start : l.FromDate;
                        var to = l.ToDate > end ? end : l.ToDate;
                        return (to - from).Days + 1;
                    });

                var leaveList = db.LeaveRequests
                    .Where(l => l.EmployeeId == emp.EmployeeId &&
                                l.Status == "Approved" &&
                                l.FromDate <= end &&
                                l.ToDate >= start)
                    .Select(l => new
                    {
                        l.FromDate,
                        l.ToDate,
                        l.Reason,
                        Type = l.LeaveTypeId   // or join LeaveType table if you want name/code
                    })
                    .ToList();

                int totalDays = DateTime.DaysInMonth(year, month);

                // ⭐ FINAL CORRECT FORMULA
                int absent = totalDays - present - leaveDays - holidayList.Count;


                return new
                {
                    emp.EmployeeId,
                    Name = emp.FirstName + " " + emp.LastName,
                    Present = present,
                    Leave = leaveDays,
                    Leaves = leaveList,   // ⭐ IMPORTANT
                    Holiday = holidayList.Count,
                    Holidays = holidayList,   // ⭐ IMPORTANT
                    Absent = absent < 0 ? 0 : absent
                };
            }).ToList();

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        // ================= AUTO GENERATION =================
        public void GenerateMonthlyAttendance(int month, int year)
        {
            var start = new DateTime(year, month, 1);
            var end = start.AddMonths(1).AddDays(-1);

            var employees = db.Employees.ToList();

            var holidays = db.Holidays
                .Where(x => x.HolidayDate >= start && x.HolidayDate <= end)
                .Select(x => x.HolidayDate)
                .ToList();

            foreach (var emp in employees)
            {
                for (DateTime date = start; date <= end; date = date.AddDays(1))
                {
                    string status = "Absent";

                    // Holiday
                    if (holidays.Contains(date))
                        status = "Holiday";

                    // Weekly Off
                    else if (date.DayOfWeek == DayOfWeek.Sunday)
                        status = "WeekOff";

                    // Leave
                    else if (db.LeaveRequests.Any(l =>
                        l.EmployeeId == emp.EmployeeId &&
                        l.Status == "Approved" &&
                        l.FromDate <= date &&
                        l.ToDate >= date))
                        status = "Leave";

                    SaveAttendance(emp.EmployeeId, date, status);
                }
            }

            db.SaveChanges();
        }

        // ================= SAFE SAVE =================
        private void SaveAttendance(int empId, DateTime date, string status)
        {
            var att = db.Attendances.FirstOrDefault(x =>
                x.EmployeeId == empId && x.Date == date);

            if (att == null)
            {
                db.Attendances.Add(new Attendance
                {
                    EmployeeId = empId,
                    Date = date,
                    Status = status
                });
            }
            else
            {
                att.Status = status;
            }
        }

        // ================= RUN ONCE =================
        public void RunMonthlyAttendanceOnce()
        {
            int month = DateTime.Now.Month;
            int year = DateTime.Now.Year;

            bool exists = db.AttendanceGenerationLogs.Any(x =>
                x.Month == month && x.Year == year);

            if (exists) return;

            GenerateMonthlyAttendance(month, year);

            db.AttendanceGenerationLogs.Add(new AttendanceGenerationLog
            {
                Month = month,
                Year = year,
                GeneratedOn = DateTime.Now
            });

            db.SaveChanges();
        }
        public JsonResult GetEmployeeDetails(int empId, int month, int year)
        {
            var start = new DateTime(year, month, 1);
            var end = start.AddMonths(1).AddDays(-1);

            var holidays = db.Holidays.ToList();

            var result = new List<object>();

            TimeSpan shiftStart = new TimeSpan(10, 0, 0);   // 10:00 AM
            TimeSpan fullDayHours = new TimeSpan(9, 0, 0);  // 9 hrs
            TimeSpan halfDayLimit = new TimeSpan(5, 0, 0);  // <5 hrs = Half Day
            TimeSpan minWork = new TimeSpan(2, 0, 0);       // <2 hrs = Absent

            for (DateTime date = start; date <= end; date = date.AddDays(1))
            {
                var att = db.Attendances
                    .FirstOrDefault(a => a.EmployeeId == empId && a.Date == date);

                var holiday = holidays.FirstOrDefault(h => h.HolidayDate == date);

                string status = "Absent";
                string workingHours = "-";
                string late = "";
                string overtime = "";

                // ================= PRIORITY 1: HOLIDAY =================
                if (holiday != null)
                {
                    status = "Holiday";
                }
                // ================= PRIORITY 2: WEEK OFF =================
                else if (date.DayOfWeek == DayOfWeek.Sunday)
                {
                    status = "WeekOff";
                }
                // ================= PRIORITY 3: ATTENDANCE =================
                else if (att != null)
                {
                    // default
                    status = string.IsNullOrEmpty(att.Status) ? "Present" : att.Status;

                    if (att.InTime != null && att.OutTime != null)
                    {
                        var wh = att.OutTime.Value - att.InTime.Value;
                        workingHours = wh.ToString(@"hh\:mm");

                        // ✅ ABSENT (VERY LOW HOURS)
                        if (wh < minWork)
                        {
                            status = "Absent";
                        }
                        // ✅ HALF DAY
                        else if (wh < halfDayLimit)
                        {
                            status = "HalfDay";
                        }
                        // ✅ PRESENT
                        else
                        {
                            status = "Present";
                        }

                        // ✅ LATE
                        if (att.InTime > shiftStart)
                        {
                            late = "Late";
                        }

                        // ✅ OVERTIME
                        if (wh > fullDayHours)
                        {
                            var ot = wh - fullDayHours;
                            overtime = ot.ToString(@"hh\:mm");
                        }
                    }
                }

                result.Add(new
                {
                    Date = date,
                    Day = date.DayOfWeek.ToString(),
                    Status = status,

                    CheckIn = att?.InTime != null ? att.InTime.Value.ToString(@"hh\:mm") : "",
                    CheckOut = att?.OutTime != null ? att.OutTime.Value.ToString(@"hh\:mm") : "",

                    WorkingHours = workingHours,
                    Late = late,
                    Overtime = overtime,

                    HolidayName = holiday?.HolidayName ?? ""
                });
            }

            return Json(result, JsonRequestBehavior.AllowGet);
        }
    }
}
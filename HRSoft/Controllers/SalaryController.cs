using HRSoft.Data;
using System;
using System.Linq;
using System.Web.Mvc;

namespace HRSoft.Controllers
{
    public class SalaryController : Controller
    {
        esankal1_erpEntities db = new esankal1_erpEntities();

        public ActionResult Index()
        {
            return View();
        }

        // ================= GENERATE =================
        [HttpPost]
        public JsonResult Generate(int empId, int month, int year)
        {
            var existing = db.Salaries.FirstOrDefault(x =>
                x.EmployeeId == empId &&
                x.Month == month &&
                x.Year == year);

            if (existing != null)
                return Json(new { success = false, message = "Salary already generated" });

            var calc = CalculateInternal(empId, month, year);

            db.Salaries.Add(new Salary
            {
                EmployeeId = empId,
                Month = month,
                Year = year,

                TotalDays = calc.TotalDays,
                PayableDays = calc.PayableDays,

                Present = calc.Present,
                HalfDays = calc.HalfDays,
                Absent = calc.Absent,
                Leaves = calc.Leaves,
                WeekOff = calc.WeekOff,
                Holidays = calc.Holidays,

                LateCount = calc.LateCount,
                LateDeduction = calc.LateDeduction,

                OTHours = calc.OTHours,
                OTAmount = calc.OTAmount,

                BasicSalary = calc.BasicSalary,
                PerDaySalary = calc.PerDaySalary,

                GrossSalary = calc.GrossSalary,
                PF = calc.PF,
                ESI = calc.ESI,
                TDS = calc.TDS,
                Deductions = calc.Deductions,
                NetSalary = calc.NetSalary,

                Status = "Unpaid"
            });

            db.SaveChanges();

            return Json(new { success = true });
        }

        // ================= CALCULATION =================
        private dynamic CalculateInternal(int empId, int month, int year)
        {
            var emp = db.Employees.FirstOrDefault(x => x.EmployeeId == empId);

            decimal basic = emp.Salary ?? 0;
            int totalDays = DateTime.DaysInMonth(year, month);
            decimal perDay = basic / totalDays;

            var start = new DateTime(year, month, 1);
            var end = start.AddMonths(1).AddDays(-1);

            var attendances = db.Attendances
                .Where(a => a.EmployeeId == empId && a.Date >= start && a.Date <= end)
                .ToList();

            var holidays = db.Holidays
                .Where(h => h.HolidayDate >= start && h.HolidayDate <= end)
                .ToList();

            int present = 0, half = 0, absent = 0, leave = 0, weekoff = 0, holiday = 0, late = 0;
            decimal totalOTHours = 0;

            TimeSpan shiftStart = new TimeSpan(10, 0, 0);   // 10 AM
            TimeSpan fullDayHours = new TimeSpan(9, 0, 0);  // 9 hrs

            for (DateTime date = start; date <= end; date = date.AddDays(1))
            {
                var att = attendances.FirstOrDefault(a => a.Date == date);
                var hol = holidays.FirstOrDefault(h => h.HolidayDate == date);

                // ================= HOLIDAY =================
                if (hol != null)
                {
                    holiday++;
                    continue;
                }

                // ================= WEEK OFF =================
                if (date.DayOfWeek == DayOfWeek.Sunday)
                {
                    weekoff++;
                    continue;
                }

                // ================= ATTENDANCE =================
                if (att != null)
                {
                    // 👉 STATUS
                    string status = att.Status ?? "Present";

                    if (status == "Leave")
                    {
                        leave++;
                        continue;
                    }

                    if (att.InTime != null && att.OutTime != null)
                    {
                        var wh = att.OutTime.Value - att.InTime.Value;

                        // 👉 HALF DAY (< 5 hrs)
                        if (wh.TotalHours < 5)
                        {
                            half++;
                        }
                        else
                        {
                            present++;
                        }

                        // 👉 LATE MARK
                        if (att.InTime > shiftStart)
                        {
                            late++;
                        }

                        // 👉 OT
                        if (wh > fullDayHours)
                        {
                            totalOTHours += (decimal)(wh - fullDayHours).TotalHours;
                        }
                    }
                    else
                    {
                        absent++;
                    }
                }
                else
                {
                    absent++;
                }
            }

            // ================= PAYABLE =================
            decimal payableDays = present + (half * 0.5m) + leave + weekoff + holiday;

            decimal lateDeduction = (late / 3) * 0.5m; // 3 late = 0.5 day
            payableDays -= lateDeduction;

            decimal gross = payableDays * perDay;

            // ================= PF / ESI / TDS =================
            decimal pf = basic * 0.12m;
            decimal esi = gross <= 21000 ? gross * 0.0075m : 0;

            decimal annual = gross * 12;
            decimal tds = annual > 500000 ? (annual - 500000) * 0.05m / 12 : 0;

            decimal deductions = pf + esi + tds;

            decimal net = gross - deductions;

            // ================= OT =================
            decimal perHour = perDay / 8;
            decimal otAmount = totalOTHours * perHour;

            net += otAmount;

            return new
            {
                BasicSalary = basic,
                PerDaySalary = perDay,

                TotalDays = totalDays,

                Present = present,
                HalfDays = half,
                Absent = absent,
                Leaves = leave,
                WeekOff = weekoff,
                Holidays = holiday,

                LateCount = late,
                LateDeduction = lateDeduction,

                PayableDays = payableDays,

                GrossSalary = gross,

                PF = pf,
                ESI = esi,
                TDS = tds,
                Deductions = deductions,

                NetSalary = net,

                OTAmount = otAmount,
                OTHours = totalOTHours
            };
        }

        // ================= MARK PAID =================
        [HttpPost]
        public JsonResult MarkPaid(int salaryId, string mode, string utr)
        {
            var sal = db.Salaries.Find(salaryId);

            if (sal == null)
                return Json(new { success = false });

            if (sal.Status == "Paid")
                return Json(new { success = false, message = "Already Paid" });

            var emp = db.Employees.FirstOrDefault(x => x.EmployeeId == sal.EmployeeId);

            sal.Status = "Paid";
            sal.PaymentMode = mode;
            sal.PaymentDate = DateTime.Now;

            // ✅ AUTO FROM EMPLOYEE TABLE
            sal.BankName = emp.BankName;
            sal.AccountNumber = emp.AccountNumber;
            sal.IFSC = emp.IFSC;

            // ✅ UTR only manual
            sal.UTRNumber = utr;

            db.SaveChanges();

            return Json(new { success = true });
        }
        // ================= LIST =================
        public JsonResult GetAll()
        {
            var data = (from s in db.Salaries
                        join e in db.Employees on s.EmployeeId equals e.EmployeeId
                        select new
                        {
                            s.SalaryId,
                            Name = e.FirstName + " " + e.LastName,
                            s.Month,
                            s.Year,
                            s.NetSalary,
                            s.Status,
                            s.PaymentMode,
                            s.PaymentDate
                        }).ToList();

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        // ================= SALARY SLIP =================
        public JsonResult GetSlip(int id)
        {
            var s = db.Salaries.FirstOrDefault(x => x.SalaryId == id);

            if (s == null)
                return Json(null, JsonRequestBehavior.AllowGet);

            var emp = db.Employees.FirstOrDefault(x => x.EmployeeId == s.EmployeeId);

            return Json(new
            {
                Name = emp.FirstName + " " + emp.LastName,
                s.Month,
                s.Year,
                s.Status,
                s.PaymentMode,
                s.PaymentDate,

                // Attendance
                s.Present,
                s.HalfDays,
                s.Absent,
                s.Leaves,
                s.WeekOff,
                s.Holidays,
                s.TotalDays,
                s.PayableDays,

                // Salary
                Basic = s.BasicSalary,
                PerDay = s.PerDaySalary,
                Gross = s.GrossSalary,
                Net = s.NetSalary,

                PF = s.PF,
                ESI = s.ESI,
                TDS = s.TDS,
                Deductions = s.Deductions,

                OTAmount = s.OTAmount,
                LateDeduction = s.LateDeduction,
                BankName = s.BankName,
                AccountNumber = s.AccountNumber,
                IFSC = s.IFSC,
                UTR = s.UTRNumber
            }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult ExportBankFile(int month, int year)
        {
            var data = (from s in db.Salaries
                        join e in db.Employees on s.EmployeeId equals e.EmployeeId
                        where s.Month == month
                           && s.Year == year
                           && s.Status == "Unpaid"
                        select new
                        {
                            e.EmployeeId,
                            Name = e.FirstName + " " + e.LastName,
                            Account = e.AccountNumber,
                            IFSC = e.IFSC,
                            Amount = s.NetSalary,
                            Mode = "NEFT"
                        }).ToList();

            // ✅ VALIDATION
            if (data.Any(x => string.IsNullOrEmpty(x.Account) || string.IsNullOrEmpty(x.IFSC)))
            {
                return Content("Missing bank details for some employees");
            }

            var grid = new System.Data.DataTable();

            // ✅ ADD EMPLOYEE ID COLUMN
            grid.Columns.Add("Employee ID");
            grid.Columns.Add("Beneficiary Name");
            grid.Columns.Add("Account Number");
            grid.Columns.Add("IFSC");
            grid.Columns.Add("Amount");
            grid.Columns.Add("Remarks");
            grid.Columns.Add("Payment Mode");
            grid.Columns.Add("Reference");

            foreach (var item in data)
            {
                grid.Rows.Add(
                    item.EmployeeId,
                    item.Name,
                    item.Account,
                    item.IFSC,
                    item.Amount,
                    null,
                    item.Mode,
                    item.EmployeeId + "-" + month + "-" + year
                );
            }

            var gv = new System.Web.UI.WebControls.GridView();
            gv.DataSource = grid;
            gv.DataBind();

            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment; filename=SalaryBankFile.xls");
            Response.ContentType = "application/ms-excel";

            System.IO.StringWriter sw = new System.IO.StringWriter();
            System.Web.UI.HtmlTextWriter htw = new System.Web.UI.HtmlTextWriter(sw);

            gv.RenderControl(htw);

            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();

            return null;
        }
    }
}
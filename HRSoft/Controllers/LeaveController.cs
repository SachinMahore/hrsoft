using HRSoft.Data;
using System;
using System.Linq;
using System.Web.Mvc;

namespace HRSoft.Controllers
{
    public class LeaveController : Controller
    {
        esankal1_erpEntities db = new esankal1_erpEntities();

        // ================= VIEW =================
        public ActionResult Index()
        {
            return View();
        }

        // ================= APPLY LEAVE =================
        [HttpPost]
        public JsonResult Apply(LeaveRequest model)
        {
            int days = model.IsHalfDay.GetValueOrDefault()
                ? 1
                : (model.ToDate - model.FromDate).Days + 1;

            var allocation = db.LeaveAllocations.FirstOrDefault(x =>
                x.EmployeeId == model.EmployeeId &&
                x.LeaveTypeId == model.LeaveTypeId &&
                x.Year == DateTime.Now.Year);

            if (allocation == null)
                return Json(new { success = false, message = "No allocation found" });

            int? balance = (allocation.TotalLeaves + allocation.CarryForward) - allocation.UsedLeaves;

            if (days > balance)
                return Json(new { success = false, message = "Insufficient balance" });

            model.TotalDays = days;
            model.Status = "Pending";
            model.CreatedDate = DateTime.Now;

            db.LeaveRequests.Add(model);
            db.SaveChanges();

            return Json(new { success = true });
        }

        // ================= GET LEAVES =================
        public JsonResult Get()
        {
            var data = (from l in db.LeaveRequests
                        join e in db.Employees on l.EmployeeId equals e.EmployeeId
                        select new
                        {
                            l.LeaveId,
                            Name = e.FirstName + " " + e.LastName,
                            l.FromDate,
                            l.ToDate,
                            l.TotalDays,
                            l.Status
                        }).ToList();

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        // ================= BALANCE =================
        public JsonResult GetBalance(int empId)
        {
            int year = DateTime.Now.Year;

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
                            lt.Code,
                            lt.Color,
                            Total = sub != null ? sub.TotalLeaves : 0,
                            Used = sub != null ? sub.UsedLeaves : 0,
                            Carry = sub != null ? sub.CarryForward : 0
                        }).ToList();

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        // ================= APPROVE =================
        [HttpPost]
        public JsonResult Approve(int id, int managerId)
        {
            var req = db.LeaveRequests.Find(id);

            if (req == null)
                return Json(new { success = false, message = "Not found" });

            if (req.Status == "Approved")
                return Json(new { success = false, message = "Already approved" });

            var allocation = db.LeaveAllocations.FirstOrDefault(x =>
                x.EmployeeId == req.EmployeeId &&
                x.LeaveTypeId == req.LeaveTypeId &&
                x.Year == DateTime.Now.Year);

            if (allocation == null)
                return Json(new { success = false, message = "No allocation" });

            int? balance = (allocation.TotalLeaves + allocation.CarryForward) - allocation.UsedLeaves;

            if (req.TotalDays > balance)
                return Json(new { success = false, message = "Insufficient balance" });

            allocation.UsedLeaves += req.TotalDays;

            req.Status = "Approved";
            req.ApprovedBy = managerId;

            db.SaveChanges();
            MarkLeaveAttendance(req.EmployeeId, req.FromDate, req.ToDate);
            return Json(new { success = true });
        }

        // ================= REJECT =================
        [HttpPost]
        public JsonResult Reject(int id)
        {
            var req = db.LeaveRequests.Find(id);

            if (req == null)
                return Json(new { success = false });

            req.Status = "Rejected";

            db.SaveChanges();

            return Json(new { success = true });
        }
        public JsonResult CheckBalance(int empId, int leaveTypeId, int days)
        {
            var allocation = db.LeaveAllocations.FirstOrDefault(x =>
                x.EmployeeId == empId &&
                x.LeaveTypeId == leaveTypeId &&
                x.Year == DateTime.Now.Year);

            if (allocation == null)
                return Json(new { success = false, message = "No allocation" }, JsonRequestBehavior.AllowGet);

            int? balance = (allocation.TotalLeaves + allocation.CarryForward) - allocation.UsedLeaves;

            if (days > balance)
                return Json(new { success = false, allowed = false, balance }, JsonRequestBehavior.AllowGet);

            return Json(new { success = true, allowed = true, balance }, JsonRequestBehavior.AllowGet);
        }
        private void MarkLeaveAttendance(int empId, DateTime from, DateTime to)
        {
            for (DateTime d = from.Date; d <= to.Date; d = d.AddDays(1))
            {
                var att = db.Attendances
                    .FirstOrDefault(x => x.EmployeeId == empId && x.Date == d);

                if (att == null)
                {
                    db.Attendances.Add(new Attendance
                    {
                        EmployeeId = empId,
                        Date = d,
                        Status = "Leave",
                        InTime = null,
                        OutTime = null
                    });
                }
                else if (att.Status != "Present")
                {
                    att.Status = "Leave";
                    att.InTime = null;
                    att.OutTime = null;
                }
            }
        }
    }
}
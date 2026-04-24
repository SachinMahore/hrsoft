using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRSoft.Models
{
    public class LeaveRequest
    {
        public int LeaveId { get; set; }
        public int EmployeeId { get; set; }
        public int LeaveTypeId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int TotalDays { get; set; }
        public bool IsHalfDay { get; set; }
        public string HalfDayType { get; set; }

        public string Status { get; set; }
        public int? ApprovedBy { get; set; }
        public string Reason { get; set; }   // ✅ add
        public DateTime CreatedDate { get; set; } = DateTime.Now; // ✅ add
    }
}
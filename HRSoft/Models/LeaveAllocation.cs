using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRSoft.Models
{
    public class LeaveAllocation
    {
        public int AllocationId { get; set; }
        public int EmployeeId { get; set; }
        public int LeaveTypeId { get; set; }
        public int TotalLeaves { get; set; }
        public int UsedLeaves { get; set; }
        public int Year { get; set; }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRSoft.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int DepartmentId { get; set; }
        public int DesignationId { get; set; }
        public decimal Salary { get; set; }
        public Nullable<bool> Status { get; set; }
        public Nullable<int> ManagerId { get; set; }
        public string BankName { get; set; }
        public string AccountNumber { get; set; }
        public string IFSC { get; set; }
        public string UPIId { get; set; }
    }
}
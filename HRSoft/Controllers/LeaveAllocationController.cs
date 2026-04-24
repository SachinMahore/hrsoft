using HRSoft.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace HRSoft.Controllers
{
    public class LeaveAllocationController : Controller
    {
        esankal1_erpEntities db = new esankal1_erpEntities();

        [HttpPost]
        public JsonResult Assign(LeaveAllocation model)
        {
            db.LeaveAllocations.Add(model);
            db.SaveChanges();
            return Json("Assigned");
        }
    }
}
using HRSoft.Controllers;
using HRSoft.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace HRSoft
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            // 🔥 AUTO GENERATE ATTENDANCE (SAFE)
            using (var db = new esankal1_erpEntities())
            {
                var controller = new AttendanceController();
                controller.RunMonthlyAttendanceOnce();
            }
        }
    }
}

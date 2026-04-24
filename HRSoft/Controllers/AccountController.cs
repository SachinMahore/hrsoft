using HRSoft.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace HRSoft.Controllers
{
    public class AccountController : Controller
    {
        esankal1_erpEntities db = new esankal1_erpEntities();

        public ActionResult Login() => View();

        [HttpPost]
        public JsonResult Login(string username, string password)
        {
            var user = db.Users.FirstOrDefault(x => x.Username == username && x.Password == password);

            if (user != null)
            {
                Session["User"] = user.Username;
                return Json("success");
            }

            return Json("fail");
        }
        public ActionResult Logout()
        {
            // Clear session
            Session.Clear();
            Session.Abandon();

            // Optional: Forms auth
            System.Web.Security.FormsAuthentication.SignOut();

            return RedirectToAction("Login", "Account");
        }
    }
}
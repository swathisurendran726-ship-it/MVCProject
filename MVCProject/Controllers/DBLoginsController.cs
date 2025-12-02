using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCProject.Models;

namespace MVCProject.Controllers
{
    public class DBLoginsController : Controller
    {
        MVCProjectEntities dbobj = new MVCProjectEntities();
        // GET: DBLogins
        public ActionResult Login_Pageload()
        {
            return View();
        }
        public ActionResult UserHome()
        {
            return RedirectToAction("Display_pageload", "DBDisplayJob");
        }
        public ActionResult AdminHome()
        {
            return View();
        }
        public ActionResult Login_click(Logins objcls)
        {
            if (ModelState.IsValid)
            {
                var val = dbobj.SP_Logcountid(objcls.username, objcls.password).First();
                if (val == 1)
                {
                    var uid = dbobj.SP_Loginid(objcls.username, objcls.password).FirstOrDefault();
                    Session["uid"] = uid;

                    var it = dbobj.SP_logtype(objcls.username, objcls.password).FirstOrDefault();
                    if (it == "User")
                    {
                        return RedirectToAction("UserHome");
                    }
                    else if (it == "Admin")
                    {
                        return RedirectToAction("AdminHome");
                    }
                }

                else
                {
                    ModelState.Clear();
                    objcls.msg = "Invalid Username and Password...!";
                    return View("Login_Pageload", objcls);
                }

            }
            else
            {
                ModelState.Clear();
                objcls.msg = "Invalid Login...!";
                return View("Login_Pageload", objcls);
            }

            return View("Login_Pageload", objcls);
        }
    }
}
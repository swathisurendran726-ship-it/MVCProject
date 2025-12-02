using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCProject.Models;

namespace MVCProject.Controllers
{
    public class DBadminController : Controller
    {
        MVCProjectEntities dbobj = new MVCProjectEntities();
        // GET: DBadmin
        public ActionResult Insertadmin_Pageload()
        {
            return View();
        }

        public ActionResult Insertadmin_click(AdminReg clsobj)
        {
            if(ModelState.IsValid)
            {
                var getmaxid = dbobj.SP_Maxlogid().FirstOrDefault();
                int mid = Convert.ToInt32(getmaxid);
                int regid = 0;
                if(mid==0)
                {
                    regid = 1;
                }
                else
                {
                    regid = mid + 1;
                }
                dbobj.SP_CompayReg(regid, clsobj.cname, clsobj.cemail, clsobj.cphone, clsobj.caddress, clsobj.cdescription);
                dbobj.SP_Logins(regid, clsobj.Username, clsobj.pass, "Admin");
                clsobj.adminmsg = "Sucessfully Registered";
                return View("Insertadmin_Pageload", clsobj);
            }
            return View("Insertadmin_Pageload", clsobj);
        }
    }
}
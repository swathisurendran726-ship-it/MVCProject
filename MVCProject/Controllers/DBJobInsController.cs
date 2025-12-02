using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCProject.Models;

namespace MVCProject.Controllers
{
    
    public class DBJobInsController : Controller
    {
        MVCProjectEntities dbobj = new MVCProjectEntities();
        // GET: DBJobIns
        public ActionResult InsertJob_Pageload()
        {

            return View();
        }
        public ActionResult InsertJob_click(JobInsert clsobj)
        {
            if(ModelState.IsValid)
            {
                int uid = Convert.ToInt32(Session["uid"]);
                dbobj.SP_Jobinsert(uid, clsobj.Jobtitle, clsobj.Jobdescr, clsobj.Location, clsobj.experience, clsobj.Skills, clsobj.JDate, clsobj.EndDate, "Available");
                clsobj.msg = "Successfully Registerd";
                return View("InsertJob_Pageload",clsobj);

            }
            return View("InsertJob_Pageload", clsobj);
        }
    }
}
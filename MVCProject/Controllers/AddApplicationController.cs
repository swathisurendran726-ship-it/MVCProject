using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCProject.Models;

namespace MVCProject.Controllers
{
    public class AddApplicationController : Controller
    {
        MVCProjectEntities dbobj = new MVCProjectEntities();
        // GET: AddApplication
        public ActionResult Application_load(int jid, int cid)
        {
            Session["cid"] = cid;
            TempData["cid"] = cid;
            Session["jid"] = jid;
            TempData["jid"] = jid;
           
            int userid = Convert.ToInt32(Session["uid"]);
            ViewBag.msg = TempData["msg"];
            var getdata = dbobj.SP_JobView(jid, cid).FirstOrDefault();
            return View(new JobInsert
            {
                Jobtitle =getdata.Job_Title,
                Jobdescr = getdata.Job_Description,
                Location = getdata.Location,
                Skills =getdata.JSkills

            });
           
        }
        public ActionResult Application_click(HttpPostedFileBase file,Applicationins clsobj)
        {
            int cid = Convert.ToInt32(Session["cid"]);
            int jid = Convert.ToInt32(Session["jid"]);
            int userid = Convert.ToInt32(Session["uid"]);
            int count = Convert.ToInt32(dbobj.SP_countuserApplied(userid, jid).FirstOrDefault());

            if(count>0)
            {
                TempData["msg"]="Already Applied";
                return RedirectToAction("Application_load", new { cid = cid, jid = jid });


            }

            if (ModelState.IsValid)
            {
                if(file.ContentLength>0)
                {
                    string fname = Path.GetFileName(file.FileName);
                    var s = Server.MapPath("~/Resume");
                    string pa = Path.Combine(s, fname);
                    file.SaveAs(pa);
                    var fullpath = Path.Combine("~/Resume", fname);
                    clsobj.Resume = fullpath;
                }
                DateTime currentDate = DateTime.Today;
                clsobj.Ap_Date = currentDate;
                clsobj.User_Id = userid;
                clsobj.Company_Id = cid;
                
                int jobid = Convert.ToInt32(Session["jid"]);
                dbobj.SP_ApInsert(userid,jid, clsobj.Resume, clsobj.Ap_Date, "Applied");

                TempData["msg"] = "Application Submitted Successfully";


                return RedirectToAction("Application_load",new { cid = cid, jid = jid });

            }
            else
            {
                TempData["msg"] = "Failed";
                return RedirectToAction("Application_load", new { cid = cid, jid = jid });
            }
        }
        
    }
}
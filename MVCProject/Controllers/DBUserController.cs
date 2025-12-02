using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCProject.Models;

namespace MVCProject.Controllers
{
    public class DBUserController : Controller
    {
        MVCProjectEntities dbobj = new MVCProjectEntities();
        // GET: DBUser
        public ActionResult Insert_Pageload()
        {
            UserReg user = new UserReg();
            user.Myqual = getQualificationData();
            return View(user);
        }
        public List<CheckBoxList> getQualificationData()
        {
            List<CheckBoxList> sts = new List<CheckBoxList>()
            {
                new CheckBoxList {Value="SSLC",Text="SSLC",IsChecked=true},
                new CheckBoxList {Value="Plus Two",Text="Plus Two",IsChecked=false},
                new CheckBoxList {Value="BCA",Text="BCA",IsChecked=false},
                new CheckBoxList {Value="MCA",Text="MCA",IsChecked=false},
                new CheckBoxList {Value="Btech",Text="Btech",IsChecked=false},
                new CheckBoxList {Value="Deploma",Text="Deploma",IsChecked=false},

            };
            return sts;
        }
        public ActionResult Insert_click(UserReg clsobj,HttpPostedFileBase file,FormCollection form)
        {
            if(ModelState.IsValid)
            {
                if(file.ContentLength>0)
                {
                    string fname = Path.GetFileName(file.FileName);
                    var s = Server.MapPath("~/Photo");
                    string pa = Path.Combine(s, fname);
                    file.SaveAs(pa);
                    var fullpath = Path.Combine("~\\Photo", fname);
                    clsobj.photo = fullpath;


                }


                var quid = string.Join(",", clsobj.selectedQual);
                clsobj.qual = quid;
                clsobj.Myqual = getQualificationData();

                var getmaxid = dbobj.SP_Maxlogid().FirstOrDefault();
                int mid = Convert.ToInt32(getmaxid);
                int regid = 0;
                if (mid == 0)
                {
                    regid = 1;
                }
                else
                {
                    regid = mid + 1;
                }

                dbobj.SP_UserReg(regid,clsobj.uname, clsobj.age, clsobj.gender, clsobj.uemail, clsobj.uphone, clsobj.uaddress, clsobj.photo, clsobj.qual, clsobj.exp, clsobj.skill,"Active");
                dbobj.SP_Logins(regid, clsobj.Username, clsobj.pass, "User");
                clsobj.usermsg = "Successfully Registerd";
                return View("Insert_Pageload", clsobj);
            }
            else
            {
                clsobj.Myqual = getQualificationData();
                return View("Insert_Pageload", clsobj);
            }

            
        }



    }
}
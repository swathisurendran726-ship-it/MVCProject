using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCProject.Models;


namespace MVCProject.Controllers
{
    public class DBDisplayJobController : Controller
    {
        MVCProjectEntities dbobj = new MVCProjectEntities();
        // GET: DBDisplayJob
        public ActionResult Display_pageload()
        {
            var joblist = new Jobsearch();
            List<string> lst = new List<string>();
            var job = dbobj.SP_SelectAllJob().ToList();
            foreach(var j in job)
            {
                var jobj = new jobList();

                jobj.Job_Id = j.Job_Id;
                jobj.Company_Id = j.Company_Id;
                jobj.Job_Title = j.Job_Title;
                jobj.Job_Description = j.Job_Description;
                jobj.Location = j.Location;
                jobj.Experience = j.Experience;
                jobj.JSkills = j.JSkills;
                jobj.JDate = j.JDate;
                jobj.EndDate = j.EndDate;

                joblist.selectjob.Add(jobj);

            }
            return View(joblist);
        }

        public ActionResult Searchjob_click(Jobsearch clsobj)
        {
            string qry = "";
            if(!string.IsNullOrWhiteSpace(clsobj.insertse.Job_Title))
            {
                qry += "and Job_Title like '%" +clsobj.insertse.Job_Title+ "%'";
            }
            if (!string.IsNullOrWhiteSpace(clsobj.insertse.JSkills))
            {
                qry += "and JSkills like '%" +clsobj.insertse.JSkills+ "%'";
            }
            if (!string.IsNullOrWhiteSpace(clsobj.insertse.Location))
            {
                qry += "and Location like '%" +clsobj.insertse.Location+ "%'";
            }
            if (!string.IsNullOrWhiteSpace(clsobj.insertse.Experience))
            {
                qry += "and Experience like '%" +clsobj.insertse.Experience+ "%'";
            }
            return View("Display_pageload", getdata(clsobj, qry));

        }

        public Jobsearch getdata(Jobsearch clsobj,string qry)
        {
            using(var con=new SqlConnection(ConfigurationManager.ConnectionStrings["ImportdataJob"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_Jobsearches", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@qry", qry);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                var joblist = new Jobsearch();
                while(dr.Read())
                {
                    var jobcls = new jobList();
                    
                        jobcls.Job_Id = Convert.ToInt32(dr["Job_Id"].ToString());
                        jobcls.Company_Id = Convert.ToInt32(dr["Company_Id"].ToString());
                        jobcls.Job_Title =dr["Job_Title"].ToString();
                        jobcls.Job_Description = dr["Job_Description"].ToString();
                        jobcls.Location = dr["Location"].ToString();
                        jobcls.Experience = dr["Experience"].ToString();
                        jobcls.JSkills = dr["JSkills"].ToString();
                        jobcls.JDate = Convert.ToDateTime(dr["JDate"].ToString());
                        jobcls.EndDate = Convert.ToDateTime(dr["EndDate"].ToString());

                        joblist.selectjob.Add(jobcls);
                    
                   
                }
                con.Close();
                return joblist;

            }

           
        }
    }
} 
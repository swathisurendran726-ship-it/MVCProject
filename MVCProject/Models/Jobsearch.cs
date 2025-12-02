using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVCProject.Models
{
    public class Jobsearch
    {
        public Jobsearch()
        {
            selectjob = new List<jobList>();
            insertse = new jobList();

        }
        public  jobList insertse { get; set; }
        public List<jobList>selectjob { get; set; }

    }
    public class jobList
    {
        public int Job_Id { get; set; }
        public int Company_Id { get; set; }
        public string Job_Title { get; set; }
        public string Job_Description { get; set; }
        public string Location { get; set; }
        public string Experience { get; set; }
        public string JSkills { get; set; }
        public System.DateTime JDate { get; set; }
        public System.DateTime EndDate { get; set; }
        public string Job_Status { get; set; }
    }
}
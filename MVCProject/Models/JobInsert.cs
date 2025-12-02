using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVCProject.Models
{
    public class JobInsert
    {
        [Required(ErrorMessage = "Enter Job Title")]
        public string Jobtitle { get; set; }
        [Required(ErrorMessage = "Enter Job Description")]
        public string Jobdescr { get; set; }
        [Required(ErrorMessage = "Enter Location")]
        public string Location { get; set; }
       
        public string experience { get; set; }
        [Required(ErrorMessage = "Enter Skills")]
        public string Skills { get; set; }
        public DateTime JDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Jobsts { get; set; }
        public string msg { get; set; }

    }
}
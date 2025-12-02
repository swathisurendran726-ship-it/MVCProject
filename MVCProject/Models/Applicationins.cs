using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVCProject.Models
{
    public class Applicationins
    {
       
        public int User_Id { get; set; }
        public int Job_Id { get; set; }

        public int Company_Id { get; set; }
        public string Resume { get; set; }
        public DateTime Ap_Date { get; set; }
        public string Ap_Status { get; set; }
        public string msg { get; set; }

    }
}
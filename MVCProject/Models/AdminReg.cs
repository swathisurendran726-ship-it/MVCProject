using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVCProject.Models
{
    public class AdminReg
    {
        [Required(ErrorMessage="Enter Company Name")]
        public string cname { get; set; }

        [EmailAddress(ErrorMessage ="Enter valid Email Id")]
        public string cemail { get; set; }

        [Required(ErrorMessage = "Enter Phone Number")]
        [RegularExpression(@"^(\d{10})$",ErrorMessage ="Enter valid Number")]
        public string cphone { get; set; }

        [Required(ErrorMessage = "Enter Address")]
        public string caddress { get; set; }

        [Required(ErrorMessage = "Enter Description")]
        public string cdescription { get; set; }

        public string Username { get; set; }
        public string pass { get; set; }
        [Compare("pass",ErrorMessage="Password mismatch")]
        public string cpassword { get; set; }
        public string adminmsg { get; set; }


    }
}
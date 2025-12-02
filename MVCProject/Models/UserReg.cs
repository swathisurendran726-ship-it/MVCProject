using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVCProject.Models
{
    public class CheckBoxList
    {
        public string Value { get; set; }
        public string Text { get; set; }
        public bool IsChecked{ get; set; }
    }

    public class UserReg
    {
        public List<CheckBoxList> Myqual { get; set; }
        public string[] selectedQual { get; set; }

        [Required(ErrorMessage = "Enter the Name")]
        public string uname { get; set; }
        [Range(18,50,ErrorMessage = "Enter the Age")]
        public int age { get; set; }
      
        public string gender { get; set; }
        [EmailAddress(ErrorMessage = "Enter valid Email Id")]
        public string uemail { get; set; }

        [Required(ErrorMessage = "Enter Phone Number")]
        [RegularExpression(@"^(\d{10})$", ErrorMessage = "Enter valid Number")]
        public string uphone { get; set; }

        [Required(ErrorMessage = "Enter Address")]
        public string uaddress { get; set; }

        public string photo { get; set; }
        public string qual { get; set; }

        public string exp { get; set; }
        public string skill { get; set; }
        public string usts { get; set; }
        public string Username { get; set; }
        public string pass { get; set; }
        [Compare("pass", ErrorMessage = "Password Mismatch")]
        public string cpassword { get; set; }
        public string usermsg { get; set; }


    }
}
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Employee
    {
        public int EmplNo { get; set; }

        [Display(Name = "First Name")]
        public string First_Name { get; set; }

        [Display(Name = "Last Name")]
        public string Last_Name { get; set; }

        public string DisplayName { get; set; }

        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        public int Facility { get; set; }
        
        [Display(Name = "Card Number")]
        public int CardNo { get; set; }

        [Display(Name = "Payroll")]
        public string PayrollNo { get; set; }

        [Display(Name = "Location")]
        public int LocationNo { get; set; }

        [Display(Name = "Shift")]
        public int RegShift { get; set; }

        [Display(Name = "Active Shift")]
        public int ActiveShift { get; set; }

        [Display(Name = "Function")]
        public int FunctionNo { get; set; }

        public string Category { get; set; }

        public int Supervisor { get; set; }

        [Display(Name = "Regular Rate")]
        public decimal RegularRate { get; set; }

        [Display(Name = "Overtime Rate")]
        public decimal OvertimeRate { get; set; }

        [Display(Name = "Sunday Rate")]
        public decimal SundayRate { get; set; }

        [Display(Name = "Bonus Rate")]
        public decimal BonusRate { get; set; }

        [Display(Name = "Double Overtime Rate")]
        public decimal DblOTRate { get; set; }

        [Display(Name = "Holiday Rate")]
        public decimal HolidayRate { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Function
    {
        public int FunctionNo { get; set; }

        public string Description { get; set; }

        public string Enabled { get; set; }

        [Display(Name = "Department")]
        public int DepartmentNo { get; set; }

        public string ClockList { get; set; }

        public string UpdateList { get; set; }

        [Display(Name = "Function Key Number")]
        public int FKeyNo { get; set; }

        [Display(Name = "Location")]
        public int LocationId { get; set; }
    }
}

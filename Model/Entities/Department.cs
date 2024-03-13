using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Department
    {
        public int DepartmentNo { get; set; }

        [Display(Name = "Description")]
        public string Descript { get; set; }

        public string Enabled { get; set; }

        [Display(Name = "Function Key Number")]
        public int FKeyNo { get; set; }
    }
}

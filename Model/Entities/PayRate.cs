using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class PayRate
    {
        [Display(Name = "Pay Code")]
        public string PayCode { get; set; }

        public string DisplayName { get; set; }

        public decimal Wage { get; set; }

        public string Enabled { get; set; }
    }
}

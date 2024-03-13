using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Shift
    {
        [Display(Name = "Shift Number")]
        public int ShiftNo { get; set; }

        [Display(Name = "Shift Name")]
        public string Name { get; set; }

        [Display(Name = "Ignore Scans Before Time")]
        //[DisplayFormat(DataFormatString = "{0:hh\\:mm\\:ss}", ApplyFormatInEditMode = true)]
        public /*TimeSpan?*/int? No_In_Before { get; set; }

        [Display(Name = "Ignore Scans After Time")]
        public int? No_Out_After { get; set; }

        [Display(Name = "Paid Hours Start Time")]
        public int? Rnd_DayIn_To { get; set; }

        [Display(Name = "Paid Hours End Time")]
        public int? Rnd_DayOut_To { get; set; }

        [Display(Name = "Round Rule")]
        public int? Rnd_DayIn_Rule { get; set; }

        [Display(Name = "Round Rule")]
        public int? Rnd_DayOut_Rule { get; set; }

        [Display(Name = "Scan Out Time")]
        public int? Out_To_Lunch { get; set; }

        [Display(Name = "Scan In Time")]
        public int? In_From_Lunch { get; set; }

        [Display(Name = "Scan Out Time")]
        public int? Out_To_Supper { get; set; }

        [Display(Name = "Scan In Time")]
        public int? In_From_Supper { get; set; }

        [Display(Name = "Lunch Start Time")]
        public int? Lunch_Start { get; set; }

        [Display(Name = "Lunch End Time")]
        public int? Lunch_End { get; set; }

        [Display(Name = "Supper Start Time")]
        public int? Supper_Start { get; set; }

        [Display(Name = "Supper End Time")]
        public int? Supper_End { get; set; }

        [Display(Name = "Round Rule")]
        public int? Rnd_LunchOut_Rule { get; set; }

        [Display(Name = "Round Rule")]
        public int? Rnd_LunchIn_Rule { get; set; }

        [Display(Name = "Round Rule")]
        public int? Rnd_BreakOut_Rule { get; set; }

        [Display(Name = "Round Rule")]
        public int? Rnd_BreakIn_Rule { get; set; }

        [Display(Name = "Paid Overtime After (in Hours)")]
        public int? OT_After { get; set; }

        [Display(Name = "Scan OUT at End of Payweek")]
        public string ENDWEEK_OUT { get; set; }

        [Display(Name = "Scan OUT at Midnight")]
        public string ENDDAY_OUT { get; set; }

        [Display(Name = "Sunday Bonus")]
        public string Pay_Sunday_Bonus { get; set; }

        [Display(Name = "OT Outside Shift")]
        public bool? OT_OUTSIDE_SHIFT_START { get; set; }

        [Display(Name = "OT Outside Shift")]
        public bool? OT_OUTSIDE_SHIFT_END { get; set; }

        [Display(Name = "OT Inside Lunch")]
        public bool? OT_INSIDE_LUNCH_END { get; set; }

        [Display(Name = "OT Inside Lunch")]
        public bool? OT_INSIDE_LUNCH_START { get; set; }

        [Display(Name = "Deduct Lunch After (in Hours)")]
        public int? Lunch_After { get; set; }

        [Display(Name = "Close Day if OUT for (in Hours)")]
        public int? DAYOUT_AFTER { get; set; }

        [Display(Name = "Rate Formula")]
        public string Rate_Formula { get; set; }

        [Display(Name = "Premium")]
        public string Premium { get; set; }
    }
}

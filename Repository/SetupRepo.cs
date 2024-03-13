using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    public class SetupRepo
    {
        private readonly DataAccess db;

        public SetupRepo()
        {
            db = new DataAccess();
        }

        #region Functions
        public List<Function> GetFunctions()
        {
            List<Function> info = new List<Function>();

            DataTable dt = db.GetData("spGetFunctions");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateFunctionObj(row));
            }

            return info;
        }

        public Function GetFunction(int functionNo)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@FunctionNo", SqlDbType.Int, 0, functionNo, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetFunction", parms);

            return PopulateFunctionObj(dt.Rows[0]);
        }

        public bool EditFunction(Function info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@FunctionNo", SqlDbType.Int, 0, info.FunctionNo, ParameterDirection.Input),
                new ParmStruct("@Description", SqlDbType.VarChar, 20, info.Description, ParameterDirection.Input),
                new ParmStruct("@DepartmentNo", SqlDbType.Int, 0, info.DepartmentNo, ParameterDirection.Input),
                new ParmStruct("@FKeyNo", SqlDbType.Int, 0, info.FKeyNo, ParameterDirection.Input),
                new ParmStruct("@LocationID", SqlDbType.Int, 0, info.LocationId, ParameterDirection.Input)
            };

            return db.SendData("spEditFunction", parms) > 0;
        }

        public bool AddFunction(Function info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@FunctionNo", SqlDbType.Int, 0, info.FunctionNo, ParameterDirection.Input),
                new ParmStruct("@Description", SqlDbType.VarChar, 20, info.Description, ParameterDirection.Input),
                new ParmStruct("@DepartmentNo", SqlDbType.Int, 0, info.DepartmentNo, ParameterDirection.Input),
                new ParmStruct("@FKeyNo", SqlDbType.Int, 0, info.FKeyNo, ParameterDirection.Input),
                new ParmStruct("@LocationID", SqlDbType.Int, 0, info.LocationId, ParameterDirection.Input)
            };

            return db.SendData("spAddFunction", parms) > 0;
        }

        public int GetNextFunctionNo()
        {
            return (int)db.GetValue("SELECT (MAX(FunctionNo)+1) FROM Functions", null, CommandType.Text);
        }

        public int ValidateFunctionNo(int funcNo)
        {
            return (int)db.GetValue($"SELECT COUNT(*) FROM Functions WHERE FunctionNo = {funcNo}", null, CommandType.Text);
        }
        #endregion

        #region Departments
        public List<Department> GetDepartments()
        {
            List<Department> info = new List<Department>();

            DataTable dt = db.GetData("spGetDepartments");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateDepartmentObj(row));
            }

            return info;
        }

        public Department GetDepartment(int departmentNo)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@DepartmentNo", SqlDbType.Int, 0, departmentNo, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetDepartment", parms);

            return PopulateDepartmentObj(dt.Rows[0]);
        }

        public bool EditDepartment(Department info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@DepartmentNo", SqlDbType.Int, 0, info.DepartmentNo, ParameterDirection.Input),
                new ParmStruct("@Descript", SqlDbType.VarChar, 20, info.Descript, ParameterDirection.Input),
                new ParmStruct("@FKeyNo", SqlDbType.Int, 0, info.FKeyNo, ParameterDirection.Input)
            };

            return db.SendData("spEditDepartment", parms) > 0;
        }

        public bool AddDepartment(Department info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@DepartmentNo", SqlDbType.Int, 0, info.DepartmentNo, ParameterDirection.Input),
                new ParmStruct("@Descript", SqlDbType.VarChar, 20, info.Descript, ParameterDirection.Input),
                new ParmStruct("@FKeyNo", SqlDbType.Int, 0, info.FKeyNo, ParameterDirection.Input)
            };

            return db.SendData("spAddDepartment", parms) > 0;
        }

        public int GetNextDepartmentNo()
        {
            return (int)db.GetValue("SELECT (MAX(DepartmentNo)+1) FROM Departments", null, CommandType.Text);
        }

        public int ValidateDepartmentNo(int depNo)
        {
            return (int)db.GetValue($"SELECT COUNT(*) FROM Departments WHERE DepartmentNo = {depNo}", null, CommandType.Text);
        }
        #endregion

        #region Pay Rates
        public List<PayRate> GetPayRates()
        {
            List<PayRate> info = new List<PayRate>();

            DataTable dt = db.GetData("spGetPayRates");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulatePayRateObj(row));
            }

            return info;
        }

        public PayRate GetPayRate(string payCode)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@PayCode", SqlDbType.VarChar, 10, payCode, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetPayRate", parms);

            return PopulatePayRateObj(dt.Rows[0]);
        }

        public bool EditPayRate(PayRate info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@PayCode", SqlDbType.VarChar, 6, info.PayCode, ParameterDirection.Input),
                new ParmStruct("@Wage", SqlDbType.Money, 0, info.Wage, ParameterDirection.Input)
            };

            return db.SendData("spEditPayRate", parms) > 0;
        }

        public bool AddPayRate(PayRate info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@PayCode", SqlDbType.VarChar, 6, info.PayCode, ParameterDirection.Input),
                new ParmStruct("@Wage", SqlDbType.Money, 0, info.Wage, ParameterDirection.Input)
            };

            return db.SendData("spAddPayRate", parms) > 0;
        }

        public int ValidatePayCode(string payCode)
        {
            return (int)db.GetValue($"SELECT COUNT(*) FROM RateCode WHERE PayCode LIKE '{payCode}'", null, CommandType.Text);
        }
        #endregion

        #region Employees
        public List<Employee> GetEmployees()
        {
            List<Employee> info = new List<Employee>();

            DataTable dt = db.GetData("spGetEmployees");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateEmployeeObj(row));
            }

            return info;
        }

        public Employee GetEmployee(int emplNo)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, emplNo, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetEmployee", parms);

            return PopulateEmployeeObj(dt.Rows[0]);
        }

        public bool EditEmployee(Employee info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, info.EmplNo, ParameterDirection.Input),
                new ParmStruct("@First_Name", SqlDbType.VarChar, 50, info.First_Name, ParameterDirection.Input),
                new ParmStruct("@Last_Name", SqlDbType.VarChar, 50, info.Last_Name, ParameterDirection.Input),
                new ParmStruct("@PayRoll", SqlDbType.VarChar, 10, info.PayrollNo, ParameterDirection.Input),
                new ParmStruct("@LocationID", SqlDbType.Int, 0, info.LocationNo, ParameterDirection.Input),
                new ParmStruct("@Shift", SqlDbType.Int, 0, info.RegShift, ParameterDirection.Input),
                new ParmStruct("@WorkDay", SqlDbType.Int, 0, info.ActiveShift, ParameterDirection.Input),
                new ParmStruct("@Reg_Dept", SqlDbType.Int, 0, info.FunctionNo, ParameterDirection.Input),
                new ParmStruct("@Category", SqlDbType.VarChar, 8, info.Category, ParameterDirection.Input),
                new ParmStruct("@Supervisor", SqlDbType.Int, 0, info.Supervisor, ParameterDirection.Input),
                new ParmStruct("@Reg_Rate", SqlDbType.Money, 0, info.RegularRate, ParameterDirection.Input),
                new ParmStruct("@OT_Rate", SqlDbType.Money, 0, info.OvertimeRate, ParameterDirection.Input),
                new ParmStruct("@Oth_Rate", SqlDbType.Money, 0, info.SundayRate, ParameterDirection.Input),
                new ParmStruct("@DOT_Rate", SqlDbType.Money, 0, info.DblOTRate, ParameterDirection.Input),
                new ParmStruct("@Hol_Rate", SqlDbType.Money, 0, info.HolidayRate, ParameterDirection.Input)
            };

            return db.SendData("spEditEmployee", parms) > 0;
        }

        public bool AddEmployee(Employee info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, info.EmplNo, ParameterDirection.Input),
                new ParmStruct("@First_Name", SqlDbType.VarChar, 50, info.First_Name, ParameterDirection.Input),
                new ParmStruct("@Last_Name", SqlDbType.VarChar, 50, info.Last_Name, ParameterDirection.Input),
                new ParmStruct("@PayRoll", SqlDbType.VarChar, 10, info.PayrollNo, ParameterDirection.Input),
                new ParmStruct("@LocationID", SqlDbType.Int, 0, info.LocationNo, ParameterDirection.Input),
                new ParmStruct("@Shift", SqlDbType.Int, 0, info.RegShift, ParameterDirection.Input),
                new ParmStruct("@WorkDay", SqlDbType.Int, 0, info.ActiveShift, ParameterDirection.Input),
                new ParmStruct("@Reg_Dept", SqlDbType.Int, 0, info.FunctionNo, ParameterDirection.Input),
                new ParmStruct("@Category", SqlDbType.VarChar, 8, info.Category, ParameterDirection.Input),
                new ParmStruct("@Supervisor", SqlDbType.Int, 0, info.Supervisor, ParameterDirection.Input),
                new ParmStruct("@Reg_Rate", SqlDbType.Money, 0, info.RegularRate, ParameterDirection.Input),
                new ParmStruct("@OT_Rate", SqlDbType.Money, 0, info.OvertimeRate, ParameterDirection.Input),
                new ParmStruct("@Oth_Rate", SqlDbType.Money, 0, info.SundayRate, ParameterDirection.Input),
                new ParmStruct("@DOT_Rate", SqlDbType.Money, 0, info.DblOTRate, ParameterDirection.Input),
                new ParmStruct("@Hol_Rate", SqlDbType.Money, 0, info.HolidayRate, ParameterDirection.Input)
            };

            return db.SendData("spAddEmployee", parms) > 0;
        }

        public int GetNextEmployeeNo()
        {
            return (int)db.GetValue("SELECT (MAX(EmplNo)+1) FROM Empl", null, CommandType.Text);
        }

        public int ValidateEmployeeNo(int emplNo)
        {
            return (int)db.GetValue($"SELECT COUNT(*) FROM Empl WHERE EmplNo = {emplNo}", null, CommandType.Text);
        }
        #endregion

        #region Cards
        public List<Card> GetCards()
        {
            List<Card> info = new List<Card>();

            DataTable dt = db.GetData("spGetCards");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(
                        new Card
                        {
                            CardNo = Convert.ToInt32(row["CardNo"]),
                            Enabled = row["Enabled"].ToString(),
                            EmplNo = Convert.ToInt32(row["EmplNo"]),
                            FullName = row["Name"].ToString()
                        }
                    );
            }

            return info;
        }

        public int ValidateCardNo(int cardNo)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@CardNo", SqlDbType.Int, 0, cardNo, ParameterDirection.Input)
            };

            return (int)db.GetValue("spValidateCard", parms);
        }

        public bool AddCard(int cardNo, int emplNo)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@CardNo", SqlDbType.Int, 0, cardNo, ParameterDirection.Input),
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, emplNo, ParameterDirection.Input)
            };

            return db.SendData("spAddCard", parms) > 0;
        }

        public bool AddCard(int cardNo, int emplNo, int hidCardLocation)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@CardNo", SqlDbType.Int, 0, cardNo, ParameterDirection.Input),
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, emplNo, ParameterDirection.Input),
                new ParmStruct("@HIDCardLocation", SqlDbType.Int, 0, hidCardLocation, ParameterDirection.Input)
            };

            return db.SendData("spAddCard", parms) > 0;
        }

        public bool DeleteCard(int cardNo, int emplNo)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@CardNo", SqlDbType.Int, 0, cardNo, ParameterDirection.Input),
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, emplNo, ParameterDirection.Input)
            };

            return db.SendData("spDeleteCard", parms) > 0;
        }

        public int GetEmplCardCount(int cardNo, int emplNo)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@CardNo", SqlDbType.Int, 0, cardNo, ParameterDirection.Input),
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, emplNo, ParameterDirection.Input)
            };

            return Convert.ToInt32(db.GetValue("spGetEmplCardCount", parms));
        }
        #endregion

        #region Locations
        public List<Location> GetLocations()
        {
            List<Location> info = new List<Location>();

            DataTable dt = db.GetData("spGetLocations");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(
                        new Location
                        {
                            LocationId = Convert.ToInt32(row["LocationId"]),
                            LocationName = row["LocationName"].ToString(),
                            Description = row["Description"].ToString()
                        }
                    );
            }

            return info;
        }

        public Location GetLocation(int locationID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@LocationID", SqlDbType.Int, 0, locationID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetLocation", parms);

            return new Location
            {
                LocationId = Convert.ToInt32(dt.Rows[0]["LocationId"]),
                LocationName = dt.Rows[0]["LocationName"].ToString(),
                Description = dt.Rows[0]["Description"].ToString()
            };
        }

        public bool AddLocation(Location info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@LocationName", SqlDbType.VarChar, 20, info.LocationName, ParameterDirection.Input),
                new ParmStruct("@Description", SqlDbType.VarChar, 100, info.Description, ParameterDirection.Input)
            };

            return db.SendData("spAddLocation", parms) > 0;
        }

        public bool EditLocation(Location info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@LocationID", SqlDbType.Int, 0, info.LocationId, ParameterDirection.Input),
                new ParmStruct("@LocationName", SqlDbType.VarChar, 20, info.LocationName, ParameterDirection.Input),
                new ParmStruct("@Description", SqlDbType.VarChar, 100, info.Description, ParameterDirection.Input)
            };

            return db.SendData("spEditLocation", parms) > 0;
        }
        #endregion

        #region Shifts
        public List<Shift> GetShifts()
        {
            List<Shift> info = new List<Shift>();

            DataTable dt = db.GetData("spGetShifts");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(new Shift
                {
                    ShiftNo = Convert.ToInt32(row["ShiftNo"]),
                    Name = row["Name"].ToString()
                });
            }

            return info;
        }

        public Shift GetShift(int shiftID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ShiftNo", SqlDbType.Int, 0, shiftID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetShift", parms);

            return new Shift
            {
                ShiftNo = Convert.ToInt32(dt.Rows[0]["ShiftNo"]),
                Name = dt.Rows[0]["Name"].ToString(),
                No_In_Before = dt.Rows[0].IsNull("No_In_Before") ? (int?)null : Convert.ToInt32(dt.Rows[0]["No_In_Before"]),
                No_Out_After = dt.Rows[0].IsNull("No_Out_After") ? (int?)null : Convert.ToInt32(dt.Rows[0]["No_Out_After"]),
                Rnd_DayIn_To = dt.Rows[0].IsNull("Rnd_DayIn_To") ? (int?)null : Convert.ToInt32(dt.Rows[0]["Rnd_DayIn_To"]),
                Rnd_DayOut_To = dt.Rows[0].IsNull("Rnd_DayOut_To") ? (int?)null : Convert.ToInt32(dt.Rows[0]["Rnd_DayOut_To"]),
                Rnd_DayIn_Rule = dt.Rows[0].IsNull("Rnd_DayIn_Rule") ? (int?)null : Convert.ToInt32(dt.Rows[0]["Rnd_DayIn_Rule"]),
                Rnd_DayOut_Rule = dt.Rows[0].IsNull("Rnd_DayOut_Rule") ? (int?)null : Convert.ToInt32(dt.Rows[0]["Rnd_DayOut_Rule"]),
                Out_To_Lunch = dt.Rows[0].IsNull("Out_To_Lunch") ? (int?)null : Convert.ToInt32(dt.Rows[0]["Out_To_Lunch"]),
                In_From_Lunch = dt.Rows[0].IsNull("In_From_Lunch") ? (int?)null : Convert.ToInt32(dt.Rows[0]["In_From_Lunch"]),
                Out_To_Supper = dt.Rows[0].IsNull("Out_To_Supper") ? (int?)null : Convert.ToInt32(dt.Rows[0]["Out_To_Supper"]),
                In_From_Supper = dt.Rows[0].IsNull("In_From_Supper") ? (int?)null : Convert.ToInt32(dt.Rows[0]["In_From_Supper"]),
                Lunch_Start = dt.Rows[0].IsNull("Lunch_Start") ? (int?)null : Convert.ToInt32(dt.Rows[0]["Lunch_Start"]),
                Lunch_End = dt.Rows[0].IsNull("Lunch_End") ? (int?)null : Convert.ToInt32(dt.Rows[0]["Lunch_End"]),
                Supper_Start = dt.Rows[0].IsNull("Supper_Start") ? (int?)null : Convert.ToInt32(dt.Rows[0]["Supper_Start"]),
                Supper_End = dt.Rows[0].IsNull("Supper_End") ? (int?)null : Convert.ToInt32(dt.Rows[0]["Supper_End"]),
                Rnd_LunchOut_Rule = dt.Rows[0].IsNull("Rnd_LunchOut_Rule") ? (int?)null : Convert.ToInt32(dt.Rows[0]["Rnd_LunchOut_Rule"]),
                Rnd_LunchIn_Rule = dt.Rows[0].IsNull("Rnd_LunchIn_Rule") ? (int?)null : Convert.ToInt32(dt.Rows[0]["Rnd_LunchIn_Rule"]),
                Rnd_BreakOut_Rule = dt.Rows[0].IsNull("Rnd_BreakOut_Rule") ? (int?)null : Convert.ToInt32(dt.Rows[0]["Rnd_BreakOut_Rule"]),
                Rnd_BreakIn_Rule = dt.Rows[0].IsNull("Rnd_BreakIn_Rule") ? (int?)null : Convert.ToInt32(dt.Rows[0]["Rnd_BreakIn_Rule"]),
                OT_After = dt.Rows[0].IsNull("OT_After") ? (int?)null : Convert.ToInt32(dt.Rows[0]["OT_After"]),
                ENDWEEK_OUT = dt.Rows[0].IsNull("ENDWEEK_OUT") ? "" : dt.Rows[0]["ENDWEEK_OUT"].ToString(),
                ENDDAY_OUT = dt.Rows[0].IsNull("ENDDAY_OUT") ? "" : dt.Rows[0]["ENDDAY_OUT"].ToString(),
                Pay_Sunday_Bonus = dt.Rows[0].IsNull("Pay_Sunday_Bonus") ? "" : dt.Rows[0]["Pay_Sunday_Bonus"].ToString(),
                OT_OUTSIDE_SHIFT_START = dt.Rows[0].IsNull("OT_OUTSIDE_SHIFT_START") ? (bool?)null : Convert.ToBoolean(dt.Rows[0]["OT_OUTSIDE_SHIFT_START"]),
                OT_OUTSIDE_SHIFT_END = dt.Rows[0].IsNull("OT_OUTSIDE_SHIFT_END") ? (bool?)null : Convert.ToBoolean(dt.Rows[0]["OT_OUTSIDE_SHIFT_END"]),
                OT_INSIDE_LUNCH_START = dt.Rows[0].IsNull("OT_INSIDE_LUNCH_START") ? (bool?)null : Convert.ToBoolean(dt.Rows[0]["OT_INSIDE_LUNCH_START"]),
                OT_INSIDE_LUNCH_END = dt.Rows[0].IsNull("OT_INSIDE_LUNCH_END") ? (bool?)null : Convert.ToBoolean(dt.Rows[0]["OT_INSIDE_LUNCH_END"]),
                Lunch_After = dt.Rows[0].IsNull("Lunch_After") ? (int?)null : Convert.ToInt32(dt.Rows[0]["Lunch_After"]),
                DAYOUT_AFTER = dt.Rows[0].IsNull("DAYOUT_AFTER") ? (int?)null : Convert.ToInt32(dt.Rows[0]["DAYOUT_AFTER"]),
                Rate_Formula = dt.Rows[0].IsNull("Rate_Formula") ? "" : dt.Rows[0]["Rate_Formula"].ToString(),
                Premium = dt.Rows[0].IsNull("Premium") ? "" : dt.Rows[0]["Premium"].ToString()
            };
        }

        public bool AddShift(Shift info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ShiftNo", SqlDbType.Int, 0, info.ShiftNo, ParameterDirection.Input),
                new ParmStruct("@Name", SqlDbType.VarChar, 15, info.Name, ParameterDirection.Input),
                new ParmStruct("@No_In_Before", SqlDbType.Int, 0, info.No_In_Before, ParameterDirection.Input),
                new ParmStruct("@No_Out_After", SqlDbType.Int, 0, info.No_Out_After, ParameterDirection.Input),
                new ParmStruct("@Rnd_DayIn_To", SqlDbType.Int, 0, info.Rnd_DayIn_To, ParameterDirection.Input),
                new ParmStruct("@Rnd_DayOut_To", SqlDbType.Int, 0, info.Rnd_DayOut_To, ParameterDirection.Input),
                new ParmStruct("@Rnd_DayIn_Rule", SqlDbType.Int, 0, info.Rnd_DayIn_Rule, ParameterDirection.Input),
                new ParmStruct("@Rnd_DayOut_Rule", SqlDbType.Int, 0, info.Rnd_DayOut_Rule, ParameterDirection.Input),
                new ParmStruct("@Out_To_Lunch", SqlDbType.Int, 0, info.Out_To_Lunch, ParameterDirection.Input),
                new ParmStruct("@In_From_Lunch", SqlDbType.Int, 0, info.In_From_Lunch, ParameterDirection.Input),
                new ParmStruct("@Out_To_Supper", SqlDbType.Int, 0, info.Out_To_Supper, ParameterDirection.Input),
                new ParmStruct("@In_From_Supper", SqlDbType.Int, 0, info.In_From_Supper, ParameterDirection.Input),
                new ParmStruct("@Lunch_Start", SqlDbType.Int, 0, info.Lunch_Start, ParameterDirection.Input),
                new ParmStruct("@Lunch_End", SqlDbType.Int, 0, info.Lunch_End, ParameterDirection.Input),
                new ParmStruct("@Supper_Start", SqlDbType.Int, 0, info.Supper_Start, ParameterDirection.Input),
                new ParmStruct("@Supper_End", SqlDbType.Int, 0, info.Supper_End, ParameterDirection.Input),
                new ParmStruct("@Rnd_LunchOut_Rule", SqlDbType.Int, 0, info.Rnd_LunchOut_Rule, ParameterDirection.Input),
                new ParmStruct("@Rnd_LunchIn_Rule", SqlDbType.Int, 0, info.Rnd_LunchIn_Rule, ParameterDirection.Input),
                new ParmStruct("@Rnd_BreakOut_Rule", SqlDbType.Int, 0, info.Rnd_BreakOut_Rule, ParameterDirection.Input),
                new ParmStruct("@Rnd_BreakIn_Rule", SqlDbType.Int, 0, info.Rnd_BreakIn_Rule, ParameterDirection.Input),
                new ParmStruct("@OT_After", SqlDbType.Int, 0, info.OT_After, ParameterDirection.Input),
                new ParmStruct("@ENDWEEK_OUT", SqlDbType.VarChar, 1, info.ENDWEEK_OUT, ParameterDirection.Input),
                new ParmStruct("@ENDDAY_OUT", SqlDbType.VarChar, 1, info.ENDDAY_OUT, ParameterDirection.Input),
                new ParmStruct("@Pay_Sunday_Bonus", SqlDbType.VarChar, 1, info.Pay_Sunday_Bonus, ParameterDirection.Input),
                new ParmStruct("@OT_OUTSIDE_SHIFT_START", SqlDbType.Bit, 0, info.OT_OUTSIDE_SHIFT_START, ParameterDirection.Input),
                new ParmStruct("@OT_OUTSIDE_SHIFT_END", SqlDbType.Bit, 0, info.OT_OUTSIDE_SHIFT_END, ParameterDirection.Input),
                new ParmStruct("@OT_INSIDE_LUNCH_END", SqlDbType.Bit, 0, info.OT_INSIDE_LUNCH_END, ParameterDirection.Input),
                new ParmStruct("@OT_INSIDE_LUNCH_START", SqlDbType.Bit, 0, info.OT_INSIDE_LUNCH_START, ParameterDirection.Input),
                new ParmStruct("@Lunch_After", SqlDbType.Int, 0, info.Lunch_After, ParameterDirection.Input),
                new ParmStruct("@DAYOUT_AFTER", SqlDbType.Int, 0, info.DAYOUT_AFTER, ParameterDirection.Input),
                new ParmStruct("@Rate_Formula", SqlDbType.VarChar, 20, info.Rate_Formula, ParameterDirection.Input),
                new ParmStruct("@Premium", SqlDbType.VarChar, 10, info.Premium, ParameterDirection.Input)
            };

            return db.SendData("spInsertShift", parms) > 0;
        }

        public bool EditShift(Shift info)
        {
            int? value;
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ShiftNo", SqlDbType.Int, 0, info.ShiftNo, ParameterDirection.Input),
                new ParmStruct("@Name", SqlDbType.VarChar, 15, info.Name, ParameterDirection.Input),
                new ParmStruct("@No_In_Before", SqlDbType.Int, 0, info.No_In_Before, ParameterDirection.Input),
                new ParmStruct("@No_Out_After", SqlDbType.Int, 0, info.No_Out_After, ParameterDirection.Input),
                new ParmStruct("@Rnd_DayIn_To", SqlDbType.Int, 0, info.Rnd_DayIn_To, ParameterDirection.Input),
                new ParmStruct("@Rnd_DayOut_To", SqlDbType.Int, 0, info.Rnd_DayOut_To, ParameterDirection.Input),
                new ParmStruct("@Rnd_DayIn_Rule", SqlDbType.Int, 0, info.Rnd_DayIn_Rule, ParameterDirection.Input),
                new ParmStruct("@Rnd_DayOut_Rule", SqlDbType.Int, 0, info.Rnd_DayOut_Rule, ParameterDirection.Input),
                new ParmStruct("@Out_To_Lunch", SqlDbType.Int, 0, info.Out_To_Lunch, ParameterDirection.Input),
                new ParmStruct("@In_From_Lunch", SqlDbType.Int, 0, info.In_From_Lunch, ParameterDirection.Input),
                new ParmStruct("@Out_To_Supper", SqlDbType.Int, 0, info.Out_To_Supper, ParameterDirection.Input),
                new ParmStruct("@In_From_Supper", SqlDbType.Int, 0, info.In_From_Supper, ParameterDirection.Input),
                new ParmStruct("@Lunch_Start", SqlDbType.Int, 0, info.Lunch_Start, ParameterDirection.Input),
                new ParmStruct("@Lunch_End", SqlDbType.Int, 0, info.Lunch_End, ParameterDirection.Input),
                new ParmStruct("@Supper_Start", SqlDbType.Int, 0, info.Supper_Start, ParameterDirection.Input),
                new ParmStruct("@Supper_End", SqlDbType.Int, 0, info.Supper_End, ParameterDirection.Input),
                new ParmStruct("@Rnd_LunchOut_Rule", SqlDbType.Int, 0, info.Rnd_LunchOut_Rule, ParameterDirection.Input),
                new ParmStruct("@Rnd_LunchIn_Rule", SqlDbType.Int, 0, info.Rnd_LunchIn_Rule, ParameterDirection.Input),
                new ParmStruct("@Rnd_BreakOut_Rule", SqlDbType.Int, 0, info.Rnd_BreakOut_Rule, ParameterDirection.Input),
                new ParmStruct("@Rnd_BreakIn_Rule", SqlDbType.Int, 0, info.Rnd_BreakIn_Rule, ParameterDirection.Input),
                new ParmStruct("@OT_After", SqlDbType.Int, 0, info.OT_After, ParameterDirection.Input),
                new ParmStruct("@ENDWEEK_OUT", SqlDbType.VarChar, 1, info.ENDWEEK_OUT, ParameterDirection.Input),
                new ParmStruct("@ENDDAY_OUT", SqlDbType.VarChar, 1, info.ENDDAY_OUT, ParameterDirection.Input),
                new ParmStruct("@Pay_Sunday_Bonus", SqlDbType.VarChar, 1, info.Pay_Sunday_Bonus, ParameterDirection.Input),
                new ParmStruct("@OT_OUTSIDE_SHIFT_START", SqlDbType.Bit, 0, info.OT_OUTSIDE_SHIFT_START, ParameterDirection.Input),
                new ParmStruct("@OT_OUTSIDE_SHIFT_END", SqlDbType.Bit, 0, info.OT_OUTSIDE_SHIFT_END, ParameterDirection.Input),
                new ParmStruct("@OT_INSIDE_LUNCH_END", SqlDbType.Bit, 0, info.OT_INSIDE_LUNCH_END, ParameterDirection.Input),
                new ParmStruct("@OT_INSIDE_LUNCH_START", SqlDbType.Bit, 0, info.OT_INSIDE_LUNCH_START, ParameterDirection.Input),
                new ParmStruct("@Lunch_After", SqlDbType.Int, 0, info.Lunch_After, ParameterDirection.Input),
                new ParmStruct("@DAYOUT_AFTER", SqlDbType.Int, 0, info.DAYOUT_AFTER, ParameterDirection.Input),
                new ParmStruct("@Rate_Formula", SqlDbType.VarChar, 20, info.Rate_Formula, ParameterDirection.Input),
                new ParmStruct("@Premium", SqlDbType.VarChar, 10, info.Premium, ParameterDirection.Input)
            };

            return db.SendData("spEditShift", parms) > 0;
        }

        public int GetNextShiftNo()
        {
            return (int)db.GetValue($"SELECT (MAX(ShiftNo)+1) FROM Shift", null, CommandType.Text);
        }

        public int ValidatShiftNo(int shiftNo)
        {
            return (int)db.GetValue($"SELECT COUNT(*) FROM Shift WHERE ShiftNo = {shiftNo}", null, CommandType.Text);
        }
        #endregion

        #region Supervisors
        public List<Supervisor> GetSupervisors()
        {
            List<Supervisor> info = new List<Supervisor>();

            DataTable dt = db.GetData("spGetSupervisors");

            foreach(DataRow row in dt.Rows)
            {
                info.Add(
                        new Supervisor
                        {
                            EmplNo = Convert.ToInt32(row["EmplNo"]),
                            FullName = row["FullName"].ToString()
                        }
                    );
            }

            return info;
        }

        public bool CreateSupervisor(int id)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, id, ParameterDirection.Input)
            };

            return db.SendData("spCreateSupervisor", parms) > 0;
        }

        public bool DemoteSupervisor(int id)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, id, ParameterDirection.Input)
            };

            return db.SendData("spDemoteSupervisor", parms) > 0;
        }
        #endregion

        #region Private Methods
        private static Employee PopulateEmployeeObj(DataRow row)
        {
            return new Employee
            {
                EmplNo = Convert.ToInt32(row["EmplNo"]),
                First_Name = row.IsNull("First_Name") ? "" : row["First_Name"].ToString(),
                Last_Name = row.IsNull("Last_Name") ? "" : row["Last_Name"].ToString(),
                DisplayName = $"{row["EmplNo"]} - {row["First_Name"]} {row["Last_Name"]}",
                FullName = row.IsNull("Name") ? "" : row["Name"].ToString(),
                Facility = row.IsNull("HIDCardLocation") ? 0 : Convert.ToInt32(row["HIDCardLocation"]),
                CardNo = row.IsNull("Card") ? 0 : Convert.ToInt32(row["Card"]),
                PayrollNo = row.IsNull("PayRoll") ? "" : row["PayRoll"].ToString(),
                LocationNo = row.IsNull("LocationId") ? 0 : Convert.ToInt32(row["LocationId"]),
                RegShift = row.IsNull("Shift") ? 0 : Convert.ToInt32(row["Shift"]),
                ActiveShift = row.IsNull("WorkDay") ? 0 : Convert.ToInt32(row["WorkDay"]),
                FunctionNo = row.IsNull("Reg_Dept") ? 0 : Convert.ToInt32(row["Reg_Dept"]),
                Category = row.IsNull("Category") ? "" : row["Category"].ToString(),
                Supervisor = row.IsNull("Supervisor") ? 0 : Convert.ToInt32(row["Supervisor"]),
                RegularRate = row.IsNull("Reg_Rate") ? 0.0m : Convert.ToDecimal(row["Reg_Rate"]),
                OvertimeRate = row.IsNull("OT_Rate") ? 0.0m : Convert.ToDecimal(row["OT_Rate"]),
                SundayRate = row.IsNull("Oth_Rate") ? 0.0m : Convert.ToDecimal(row["Oth_Rate"]),
                BonusRate = row.IsNull("Bonus") ? 0.0m : Convert.ToDecimal(row["Bonus"]),
                DblOTRate = row.IsNull("DOT_Rate") ? 0.0m : Convert.ToDecimal(row["DOT_Rate"]),
                HolidayRate = row.IsNull("Hol_Rate") ? 0.0m : Convert.ToDecimal(row["Hol_Rate"])
            };
        }

        private static PayRate PopulatePayRateObj(DataRow row)
        {
            PayRate info = new PayRate
            {
                PayCode = row["PayCode"].ToString(),
                Enabled = row["Enabled"].ToString()
            };

            if (row.IsNull("Wage"))
                info.Wage = 0.0m;
            else
                info.Wage = Convert.ToDecimal(row["Wage"]);

            info.DisplayName = $"{info.PayCode} - {info.Wage}";

            return info;
        }

        private static Department PopulateDepartmentObj(DataRow row)
        {
            Department info = new Department
            {
                DepartmentNo = Convert.ToInt32(row["DepartmentNo"]),
                Descript = row["Descript"].ToString(),
                Enabled = row["Enabled"].ToString()
            };

            if (row.IsNull("FKeyNo"))
                info.FKeyNo = 0;
            else
                info.FKeyNo = Convert.ToInt32(row["FKeyNo"]);

            return info;
        }

        private static Function PopulateFunctionObj(DataRow row)
        {
            Function info = new Function
            {
                FunctionNo = Convert.ToInt32(row["FunctionNo"]),
                Description = row["Description"].ToString(),
                Enabled = row["Enabled"].ToString(),
                DepartmentNo = Convert.ToInt32(row["DepartmentNo"]),
                LocationId = row.IsNull("LocationId") ? 0 : Convert.ToInt32(row["LocationId"])
            };

            if (row.IsNull("FKeyNo"))
                info.FKeyNo = 0;
            else
                info.FKeyNo = Convert.ToInt32(row["FKeyNo"]);

            return info;
        }
        #endregion
    }
}

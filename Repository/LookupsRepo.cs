using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class LookupsRepo
    {
        private DataAccess db;

        public LookupsRepo()
        {
            db = new DataAccess();
        }

        public string GetFunctionName(int funcID)
        {
            return db.GetValue($"SELECT UPPER(Description) FROM Functions WHERE FunctionNo = {funcID}", null, CommandType.Text).ToString();
        }

        public List<Function> GetFunctions()
        {
            List<Function> functions = new List<Function>();

            functions.Add(new Function { FunctionNo = 0, Description = "---All Functions---" });

            DataTable dt = db.GetData("spGetFunctionsWithNames");

            foreach (DataRow row in dt.Rows)
            {
                functions.Add(
                        new Function
                        {
                            FunctionNo = Convert.ToInt32(row["FunctionNo"]),
                            Description = row["Description"].ToString().ToLower()
                        }
                    );
            }

            return functions;
        }

        public List<Employee> GetEmployees()
        {
            List<Employee> employees = new List<Employee>();

            DataTable dt = db.GetData("spGetEmployeeList");

            foreach (DataRow row in dt.Rows)
            {
                employees.Add(
                        new Employee
                        {
                            EmplNo = Convert.ToInt32(row["EmplNo"]),
                            FullName = row["FullName"].ToString()
                        }
                    );
            }

            return employees;
        }

        public List<Location> GetLocations()
        {
            List<Location> locations = new List<Location>();

            DataTable dt = db.GetData("SELECT * FROM Locations ORDER BY LocationId", null, CommandType.Text);

            foreach (DataRow row in dt.Rows)
            {
                locations.Add(
                        new Location
                        {
                            LocationId = Convert.ToInt32(row["LocationId"]),
                            LocationName = row["Description"].ToString()
                        }
                    );
            }

            return locations;
        }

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

        public List<string> GetCategories()
        {
            List<string> info = new List<string>();

            DataTable dt = db.GetData("SELECT DISTINCT Category FROM Empl", null, CommandType.Text);

            foreach(DataRow row in dt.Rows)
                info.Add(row["Category"].ToString());

            return info;
        }

        public List<Shift> GetShifts()
        {
            List<Shift> info = new List<Shift>();

            DataTable dt = db.GetData("spGetShifts");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(
                        new Shift
                        {
                            ShiftNo = Convert.ToInt32(row["ShiftNo"]),
                            Name = row["Name"].ToString()
                        }
                    );
            }

            return info;
        }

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
                            Enabled = row["Enabled"].ToString()
                        }
                    );
            }

            return info;
        }

        public List<PayPeriod> GetPayPeriods()
        {
            List<PayPeriod> payPeriods = new List<PayPeriod>();

            DataTable dt = db.GetData("spGetPayWeeks");

            foreach (DataRow row in dt.Rows)
            {
                payPeriods.Add(
                        new PayPeriod
                        {
                            PayWeekNo = Convert.ToInt32(row["PayWeekNo"]),
                            PayWeek = row["PayWeek"].ToString(),
                            StartiDate = Convert.ToInt32(row["StartiDate"]),
                            EndiDate = Convert.ToInt32(row["EndiDate"]),
                            State = Convert.ToInt32(row["State"]),
                            StartDate = row["StartDate"].ToString(),
                            EndDate = row["EndDate"].ToString()
                        }
                    );
            }

            return payPeriods;
        }

        public int GetStartiDate(int payWeekNo)
        {
            return (int)db.GetValue($"SELECT COALESCE(StartiDate, 0) FROM PayPeriod WHERE PayWeekNo = {payWeekNo}", null, CommandType.Text);
        }

        public int GetEndiDate(int payWeekNo)
        {
            return (int)db.GetValue($"SELECT COALESCE(EndiDate, 0) FROM PayPeriod WHERE PayWeekNo = {payWeekNo}", null, CommandType.Text);
        }

        public string GetStartDate(int payWeekNo)
        {
            return Convert.ToDateTime(db.GetValue($"SELECT StartDate FROM PayPeriod WHERE PayWeekNo = {payWeekNo}", null, CommandType.Text)).ToString("yyyy-MM-dd");
        }

        public string GetEndDate(int payWeekNo)
        {
            return Convert.ToDateTime(db.GetValue($"SELECT EndDate FROM PayPeriod WHERE PayWeekNo = {payWeekNo}", null, CommandType.Text)).ToString("yyyy-MM-dd");
        }
    }
}

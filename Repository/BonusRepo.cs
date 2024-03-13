using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using Types;

namespace Repository
{
    public class BonusRepo
    {
        private readonly DataAccess db;

        public BonusRepo()
        {
            db = new DataAccess();
        }

        public List<Bonus> CalcBonusForEmplAtFunc(int emplNo, DateTime date, int bonusType, int funcNo)
        {
            List<Bonus> info = new List<Bonus>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, emplNo, ParameterDirection.Input),
                new ParmStruct("@Workdate", SqlDbType.DateTime, 0, date.ToString("yyyy-MM-dd"), ParameterDirection.Input),
                new ParmStruct("@BonusType", SqlDbType.Int, 0, bonusType, ParameterDirection.Input),
                new ParmStruct("@FuncNo", SqlDbType.Int, 0, funcNo, ParameterDirection.Input),
                new ParmStruct("@TotalDailyPan", SqlDbType.Int, 0, 0, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("sp_CalcBonusForEmplAtFunc", parms);

            foreach(DataRow row in dt.Rows)
            {
                info.Add(PopulateBonusObj(row));
            }

            return info;
        }

        public List<Bonus> CalcBonusForEmplOnDate(int emplNo, DateTime date, int bonusType)
        {
            List<Bonus> info = new List<Bonus>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, emplNo, ParameterDirection.Input),
                new ParmStruct("@Workdate", SqlDbType.DateTime, 0, date.ToString("yyyy-MM-dd"), ParameterDirection.Input),
                new ParmStruct("@BonusType", SqlDbType.Int, 0, bonusType, ParameterDirection.Input),
                new ParmStruct("@TotalPanQty", SqlDbType.Int, 0, 0, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("sp_CalcBonusForEmplOnDate", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateBonusObj(row));
            }

            return info;
        }

        public List<Bonus> CalcBonusAtFunc(List<Employee> emps, DateTime date, int bonusType, int funcNo)
        {
            List<Bonus> info = new List<Bonus>();

            foreach(Employee emp in emps)
            {
                List<ParmStruct> parms = new List<ParmStruct>
                {
                    new ParmStruct("@EmplNo", SqlDbType.Int, 0, emp.EmplNo, ParameterDirection.Input),
                    new ParmStruct("@Workdate", SqlDbType.DateTime, 0, date.ToString("yyyy-MM-dd"), ParameterDirection.Input),
                    new ParmStruct("@BonusType", SqlDbType.Int, 0, bonusType, ParameterDirection.Input),
                    new ParmStruct("@FuncNo", SqlDbType.Int, 0, funcNo, ParameterDirection.Input),
                    new ParmStruct("@TotalDailyPan", SqlDbType.Int, 0, 0, ParameterDirection.Input)
                };

                db.SendData("sp_CalcBonusForEmplAtFunc", parms);
            }

            List<ParmStruct> parms2 = new List<ParmStruct>
            {
                new ParmStruct("@Date", SqlDbType.Int, 0, Convert.ToInt32(date.ToString("yyyyMMdd")), ParameterDirection.Input),
                new ParmStruct("@BonusType", SqlDbType.Int, 0, bonusType, ParameterDirection.Input),
                new ParmStruct("@FuncNo", SqlDbType.Int, 0, funcNo, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetBonus", parms2);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateBonusObj(row));
            }

            return info;
        }

        public List<Bonus> CalcBonusOnDate(List<Employee> emps, DateTime date, int bonusType)
        {
            List<Bonus> info = new List<Bonus>();

            foreach(Employee emp in emps)
            {
                List<ParmStruct> parms = new List<ParmStruct>
                {
                    new ParmStruct("@EmplNo", SqlDbType.Int, 0, emp.EmplNo, ParameterDirection.Input),
                    new ParmStruct("@Workdate", SqlDbType.DateTime, 0, date.ToString("yyyy-MM-dd"), ParameterDirection.Input),
                    new ParmStruct("@BonusType", SqlDbType.Int, 0, bonusType, ParameterDirection.Input),
                    new ParmStruct("@TotalPanQty", SqlDbType.Int, 0, 0, ParameterDirection.Input)
                };

                db.SendData("sp_CalcBonusForEmplOnDate", parms);
            }

            List<ParmStruct> parms2 = new List<ParmStruct>
            {
                new ParmStruct("@Date", SqlDbType.Int, 0, Convert.ToInt32(date.ToString("yyyyMMdd")), ParameterDirection.Input),
                new ParmStruct("@BonusType", SqlDbType.Int, 0, bonusType, ParameterDirection.Input),
                new ParmStruct("@FuncNo", SqlDbType.Int, 0, 0, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetBonus", parms2);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateBonusObj(row));
            }

            return info;
        }

        private static Bonus PopulateBonusObj(DataRow row)
        {
            Bonus info = new Bonus
            {
                Start_Date = Convert.ToInt32(row["Start_Date"]),
                EmplNo = Convert.ToInt32(row["EmplNo"]),
                Product = Convert.ToInt32(row["Product"])
            };

            if (row.IsNull("BonusType"))
                info.BonusType = null;
            else
                info.BonusType = Convert.ToInt32(row["BonusType"]);
            if (row.IsNull("ProdName"))
                info.ProdName = "";
            else
                info.ProdName = row["ProdName"].ToString();
            if (row.IsNull("ProdTarget"))
                info.ProdTarget = null;
            else
                info.ProdTarget = Convert.ToDecimal(row["ProdTarget"]);
            if (row.IsNull("ProdRate"))
                info.ProdRate = null;
            else
                info.ProdRate = Convert.ToDecimal(row["ProdRate"]);
            if (row.IsNull("ProdConv"))
                info.ProdConv = null;
            else
                info.ProdConv = Convert.ToDecimal(row["ProdConv"]);
            if (row.IsNull("Total_Lbs"))
                info.Total_Lbs = null;
            else
                info.Total_Lbs = Convert.ToInt32(row["Total_Lbs"]);
            if (row.IsNull("Sum_Units"))
                info.Sum_Units = null;
            else
                info.Sum_Units = Convert.ToInt32(row["Sum_Units"]);
            if (row.IsNull("AvgWgtPerUnit"))
                info.AvgWgtPerUnit = null;
            else
                info.AvgWgtPerUnit = Convert.ToDecimal(row["AvgWgtPerUnit"]);
            if (row.IsNull("Hrs_Worked"))
                info.Hrs_Worked = null;
            else
                info.Hrs_Worked = Convert.ToDecimal(row["Hrs_Worked"]);
            if (row.IsNull("Empl_Units"))
                info.Empl_Units = null;
            else
                info.Empl_Units = Convert.ToDecimal(row["Empl_Units"]);
            if (row.IsNull("EmplRate"))
                info.EmplRate = null;
            else
                info.EmplRate = Convert.ToDecimal(row["EmplRate"]);
            if (row.IsNull("BonusWgt"))
                info.BonusWgt = null;
            else
                info.BonusWgt = Convert.ToDecimal(row["BonusWgt"]);
            if (row.IsNull("BonusAmount"))
                info.BonusAmount = null;
            else
                info.BonusAmount = Convert.ToDecimal(row["BonusAmount"]);
            if (row.IsNull("TargetPay"))
                info.TargetPay = null;
            else
                info.TargetPay = Convert.ToDecimal(row["TargetPay"]);
            if (row.IsNull("BonusPay"))
                info.BonusPay = null;
            else
                info.BonusPay = Convert.ToDecimal(row["BonusPay"]);
            if (row.IsNull("InsertedAt"))
                info.InsertedAt = null;
            else
                info.InsertedAt = Convert.ToDateTime(row["InsertedAt"]);
            if (row.IsNull("ModifiedAt"))
                info.ModifiedAt = null;
            else
                info.ModifiedAt = Convert.ToDateTime(row["ModifiedAt"]);
            if (row.IsNull("DoRefresh"))
                info.DoRefresh = null;
            else
                info.DoRefresh = Convert.ToBoolean(row["DoRefresh"]);

            return info;
        }
    }
}

using Microsoft.Reporting.WebForms;
using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace WebFrontEnd.Controllers
{
    public class BonusController : Controller
    {
        private readonly LookupsService lookups = new LookupsService();
        private readonly BonusService service = new BonusService();
        private List<BonusType> bonusTypes = new List<BonusType>
        {
            new BonusType{BonusTypeID = 1, BonusTypeName = "A"},
            new BonusType{BonusTypeID = 2, BonusTypeName = "B"},
            new BonusType{BonusTypeID = 3, BonusTypeName = "C"},
            new BonusType{BonusTypeID = 4, BonusTypeName = "D"}
        };

        public ActionResult Index()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View();
            }
        }

        public ActionResult BonusByDate()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<Employee> emps = new List<Employee>();
                emps = lookups.GetEmployees();
                emps.Insert(0, new Employee { EmplNo = 0, FullName = "---All Employees---" });

                ViewBag.Employees = emps;
                ViewBag.BonusTypes = bonusTypes;
                ViewBag.Functions = lookups.GetFunctions();

                return View();
            }
        }

        [HttpPost]
        public ActionResult BonusByDate(int emplNo, DateTime? date, int bonusType, int functionNo)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<Employee> emps = new List<Employee>();
                emps = lookups.GetEmployees();
                emps.Insert(0, new Employee { EmplNo = 0, FullName = "---All Employees---" });

                ViewBag.Employees = emps;
                ViewBag.BonusTypes = bonusTypes;
                ViewBag.Functions = lookups.GetFunctions();

                if (!date.HasValue)
                {
                    ViewBag.Msg = "Date is required!";
                    return View();
                }

                string bonType = "";

                switch (bonusType)
                {
                    case 1:
                        bonType = "A";
                        break;
                    case 2:
                        bonType = "B";
                        break;
                    case 3:
                        bonType = "C";
                        break;
                    case 4:
                        bonType = "D";
                        break;
                    default:
                        bonType = "";
                        break;
                }

                List<Bonus> info;

                if (emplNo == 0)//All Employees
                {
                    if (functionNo == 0)//All Functions
                    {
                        info = service.CalcBonusOnDate(lookups.GetEmployees(), date.Value, bonusType);
                    }
                    else//Specific Function
                    {
                        info = service.CalcBonusAtFunc(lookups.GetEmployees(), date.Value, bonusType, functionNo);
                    }
                }
                else//Specific Employee
                {
                    if (functionNo == 0)//All Functions
                    {
                        info = service.CalcBonusForEmplOnDate(emplNo, date.Value, bonusType);
                    }
                    else//Specific Function
                    {
                        info = service.CalcBonusForEmplAtFunc(emplNo, date.Value, bonusType, functionNo);
                    }
                }

                TempData["Report"] = GenerateBonusReport(info, date.Value, bonType);

                return RedirectToAction("DisplayBonus");
            }
        }

        public ActionResult DisplayBonus()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                if (TempData["Report"] == null)
                    ViewBag.Report = new ReportViewer();
                else
                    ViewBag.Report = TempData["Report"];


                return View();
            }
        }

        private ReportViewer GenerateBonusReport(List<Bonus> info, DateTime date, string bonusType)
        {
            ReportViewer reportViewer = new ReportViewer();
            reportViewer.ProcessingMode = ProcessingMode.Local;
            reportViewer.AsyncRendering = false;
            reportViewer.SizeToReportContent = true;
            reportViewer.LocalReport.EnableHyperlinks = true;
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\BonusReport.rdlc";

            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("BonusInfo", info));

            ReportParameter parm = new ReportParameter("genDateTime", DateTime.Now.ToString("dddd, MMMM dd, yyyy"));
            ReportParameter parm2 = new ReportParameter("dateTime", date.ToString("dddd, MMMM dd, yyyy"));
            ReportParameter parm3 = new ReportParameter("bonusType", bonusType);
            reportViewer.LocalReport.SetParameters(parm);
            reportViewer.LocalReport.SetParameters(parm2);
            reportViewer.LocalReport.SetParameters(parm3);

            return reportViewer;
        }
    }
}
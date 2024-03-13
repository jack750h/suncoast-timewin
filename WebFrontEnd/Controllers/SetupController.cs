using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Web;
using System.Web.Mvc;

namespace WebFrontEnd.Controllers
{
    public class SetupController : Controller
    {

        #region Test
        public ActionResult GertInformaiton()
        {
            if (Session["USername"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }

        public ActionResult GetInformation()
        {
            if (Session["Username"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }

        public ActionResult GetDBInfo()
        {
            if (Session["Username"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }

        public ActionResult GetDB()
        {
            if (Session["Username"] == null)
                return View();

            return View();
        }
        #endregion

        private readonly SetupService service = new SetupService();
        private readonly LookupsService lookups = new LookupsService();
        private List<RoundRule> roundRules = new List<RoundRule>
        {
            new RoundRule { ID = null, Name = "" },
            new RoundRule { ID = 1, Name = "No_Round" },
            new RoundRule { ID = 2, Name = "Ignore" },
            new RoundRule { ID = 3, Name = "Replace w/ Out" },
            new RoundRule { ID = 4, Name = "Rnd_Up_15Min" },
            new RoundRule { ID = 5, Name = "Rnd_Up_30Min" },
            new RoundRule { ID = 6, Name = "Rnd_Up_Hr" },
            new RoundRule { ID = 7, Name = "Rnd_To_15Min" },
            new RoundRule { ID = 8, Name = "Rnd_To_30Min" },
            new RoundRule { ID = 9, Name = "Rnd_To_Hr" },
            new RoundRule { ID = 10, Name = "Rnd_Back_15Min" },
            new RoundRule { ID = 11, Name = "Rnd_Back_30Min" },
            new RoundRule { ID = 12, Name = "Rnd_Back_Hr" },
            new RoundRule { ID = 13, Name = "OT_Prior" }
        };

        private List<string> yesNo = new List<string>
        {
            null,
            "Y",
            "N"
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

        #region Function
        public ActionResult ViewFunctions()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(service.GetFunctions());
            }
        }

        public ActionResult EditFunction(int id)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.Departments = service.GetDepartments();
                ViewBag.Locations = lookups.GetLocations();
                ViewBag.ErrorCount = 0;

                return View(service.GetFunction(id));
            }
        }

        [HttpPost]
        public ActionResult EditFunction(Function info)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.Departments = service.GetDepartments();
                ViewBag.Locations = lookups.GetLocations();

                List<string> errors = ValidateExistingFunction(info);

                ViewBag.ErrorCount = errors.Count;

                if (errors.Count > 0)
                {
                    ViewBag.Errors = errors;
                    return View(info);
                }

                return RedirectToAction("ViewFunctions");
            }
        }

        public ActionResult AddFunction()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.Departments = service.GetDepartments();
                ViewBag.Locations = lookups.GetLocations();

                ViewBag.ErrorCount = 0;

                Function info = new Function()
                {
                    FunctionNo = service.GetNextFunctionNo()
                };

                return View(info);
            }
        }

        [HttpPost]
        public ActionResult AddFunction(Function info)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.Departments = service.GetDepartments();
                ViewBag.Locations = lookups.GetLocations();

                List<string> errors = ValidateNewFunction(info);

                ViewBag.ErrorCount = errors.Count;

                if (errors.Count > 0)
                {
                    ViewBag.Errors = errors;
                    return View(info);
                }

                return RedirectToAction("ViewFunctions");
            }
        }
        #endregion

        #region Department
        public ActionResult ViewDepartments()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(service.GetDepartments());
            }
        }

        public ActionResult EditDepartment(int id)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.ErrorCount = 0;

                return View(service.GetDepartment(id));
            }
        }

        [HttpPost]
        public ActionResult EditDepartment(Department info)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<string> errors = ValidateExistingDepartment(info);

                ViewBag.ErrorCount = errors.Count;

                if (errors.Count > 0)
                {
                    ViewBag.Errors = errors;
                    return View(info);
                }

                return RedirectToAction("ViewDepartments");
            }
        }

        public ActionResult AddDepartment()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.ErrorCount = 0;

                Department info = new Department()
                {
                    DepartmentNo = service.GetNextDepartmentNo()
                };

                return View(info);
            }
        }

        [HttpPost]
        public ActionResult AddDepartment(Department info)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<string> errors = ValidateNewDepartment(info);

                ViewBag.ErrorCount = errors.Count;

                if (errors.Count > 0)
                {
                    ViewBag.Errors = errors;
                    return View(info);
                }

                return RedirectToAction("ViewDepartments");
            }
        }
        #endregion

        #region Pay Rate
        public ActionResult ViewPayRates()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(service.GetPayRates());
            }
        }

        public ActionResult EditPayRate(string id)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.ErrorCount = 0;
                
                return View(service.GetPayRate(id));
            }
        }

        [HttpPost]
        public ActionResult EditPayRate(PayRate info)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<string> errors = ValidateExistingPayRate(info);

                ViewBag.ErrorCount = errors.Count;

                if (errors.Count > 0)
                {
                    ViewBag.Errors = errors;
                    return View(info);
                }

                return RedirectToAction("ViewPayRates");
            }
        }

        public ActionResult AddPayRate()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.ErrorCount = 0;

                return View(new PayRate());
            }
        }

        [HttpPost]
        public ActionResult AddPayRate(PayRate info)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<string> errors = ValidateNewPayRate(info);

                ViewBag.ErrorCount = errors.Count;

                if (errors.Count > 0)
                {
                    ViewBag.Errors = errors;
                    return View(info);
                }

                return RedirectToAction("ViewPayRates");
            }
        }
        #endregion

        #region Employee
        public ActionResult ViewEmployees()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(service.GetEmployees());
            }
        }

        public ActionResult EditEmployee(int id)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<Function> funcs = service.GetFunctions();
                int index = funcs.FindIndex(x => x.FunctionNo == 1);
                funcs.RemoveAt(index);
                index = funcs.FindIndex(x => x.FunctionNo == 5);
                funcs.RemoveAt(index);

                ViewBag.Departments = service.GetDepartments();
                ViewBag.Locations = lookups.GetLocations();
                ViewBag.Functions = funcs;
                ViewBag.PayRates = service.GetPayRates();
                ViewBag.Supervisors = lookups.GetSupervisors();
                ViewBag.Categories = lookups.GetCategories();
                ViewBag.Shifts = lookups.GetShifts();

                return View(service.GetEmployee(id));
            }
        }

        [HttpPost]
        public ActionResult EditEmployee(Employee info)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<Function> funcs = service.GetFunctions();
                int index = funcs.FindIndex(x => x.FunctionNo == 1);
                funcs.RemoveAt(index);
                index = funcs.FindIndex(x => x.FunctionNo == 5);
                funcs.RemoveAt(index);

                ViewBag.Departments = service.GetDepartments();
                ViewBag.Locations = lookups.GetLocations();
                ViewBag.Functions = funcs;
                ViewBag.PayRates = service.GetPayRates();
                ViewBag.Supervisors = lookups.GetSupervisors();
                ViewBag.Categories = lookups.GetCategories();
                ViewBag.Shifts = lookups.GetShifts();

                if (string.IsNullOrEmpty(info.First_Name) || string.IsNullOrWhiteSpace(info.First_Name) || info.First_Name.Length > 50)
                {
                    ViewBag.Msg = "First Name is required and must be less than 50 characters.";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.Last_Name) || string.IsNullOrWhiteSpace(info.Last_Name) || info.Last_Name.Length > 50)
                {
                    ViewBag.Msg = "Last Name  is required and must be less than 50 characters.";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.PayrollNo) || string.IsNullOrWhiteSpace(info.PayrollNo))
                {
                    info.PayrollNo = "";
                }
                if (string.IsNullOrEmpty(info.Category) || string.IsNullOrWhiteSpace(info.Category))
                {
                    info.Category = "";
                }
                if (!service.EditEmployee(info))
                {
                    ViewBag.Msg = "There was a problem editing that employee, please check your connection and try again or contact your systems administrator.";
                    return View(info);
                }

                return RedirectToAction("ViewEmployees");
            }
        }

        public ActionResult AddEmployee()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<Function> funcs = service.GetFunctions();
                int index = funcs.FindIndex(x => x.FunctionNo == 1);
                funcs.RemoveAt(index);
                index = funcs.FindIndex(x => x.FunctionNo == 5);
                funcs.RemoveAt(index);

                ViewBag.Departments = service.GetDepartments();
                ViewBag.Locations = lookups.GetLocations();
                ViewBag.Functions = funcs;
                ViewBag.PayRates = service.GetPayRates();
                ViewBag.Supervisors = lookups.GetSupervisors();
                ViewBag.Categories = lookups.GetCategories();
                ViewBag.Shifts = lookups.GetShifts();

                Employee info = new Employee()
                {
                    EmplNo = service.GetNextEmployeeNo(),
                    First_Name = "NEW",
                    Last_Name = "EMPLOYEE"
                };

                return View(info);
            }
        }

        [HttpPost]
        public ActionResult AddEmployee(Employee info)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                List<Function> funcs = service.GetFunctions();
                int index = funcs.FindIndex(x => x.FunctionNo == 1);
                funcs.RemoveAt(index);
                index = funcs.FindIndex(x => x.FunctionNo == 5);
                funcs.RemoveAt(index);

                ViewBag.Departments = service.GetDepartments();
                ViewBag.Locations = lookups.GetLocations();
                ViewBag.Functions = funcs;
                ViewBag.PayRates = service.GetPayRates();
                ViewBag.Supervisors = lookups.GetSupervisors();
                ViewBag.Categories = lookups.GetCategories();
                ViewBag.Shifts = lookups.GetShifts();

                if (string.IsNullOrEmpty(info.First_Name) || string.IsNullOrWhiteSpace(info.First_Name) || info.First_Name.Length > 50)
                {
                    ViewBag.Msg = "First Name is required and must be less than 50 characters.";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.Last_Name) || string.IsNullOrWhiteSpace(info.Last_Name) || info.Last_Name.Length > 50)
                {
                    ViewBag.Msg = "Last Name  is required and must be less than 50 characters.";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.PayrollNo) || string.IsNullOrWhiteSpace(info.PayrollNo) /*|| info.PayrollNo.Length > 10*/)
                {
                    info.PayrollNo = "";
                }
                if (string.IsNullOrEmpty(info.Category) || string.IsNullOrWhiteSpace(info.Category) /*|| info.Category.Length > 8*/)
                {
                    info.Category = "";
                }
                if (!service.AddEmployee(info))
                {
                    ViewBag.Msg = "There was a problem adding that employee, please check your connection and try again or contact your systems administrator.";
                    return View(info);
                }

                return RedirectToAction("ViewEmployees");
            }
        }
        #endregion

        #region Cards
        public ActionResult DeleteCard(int cardNo, int emplNo)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                service.DeleteCard(cardNo, emplNo);

                return RedirectToAction("ViewCards");
            }
        }

        public ActionResult ViewCards()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(service.GetCards());
            }
        }

        public ActionResult AddCard()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.Employees = lookups.GetEmployees();

                return View(new Card());
            }
        }

        [HttpPost]
        public ActionResult AddCard(Card info, string hidCardLocation)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.Employees = lookups.GetEmployees();

                if (info.CardNo <= 0)
                {
                    ViewBag.Msg = "Card number cannot be a negative number or zero.";
                    return View(info);
                }
                if (service.ValidateCardNo(info.CardNo) > 0)
                {
                    ViewBag.Msg = "That card number has already been taken, please try another.";
                    return View(info);
                }
                if (service.GetEmplCardCount(info.CardNo, info.EmplNo) > 0)
                {
                    ViewBag.Msg = "Employee cannot have more than one active card!";
                    return View(info);
                }
                if (!string.IsNullOrEmpty(hidCardLocation) && !string.IsNullOrWhiteSpace(hidCardLocation))
                {
                    if (!int.TryParse(hidCardLocation, out int hidCard))
                    {
                        ViewBag.Msg = "HID Card Location must be a number!";
                        return View(info);
                    }
                }
                if (!service.AddCard(info.CardNo, info.EmplNo, hidCardLocation))
                {
                    ViewBag.Msg = "There was a problem saving that card, please check your connection and try again or contact your systems administrator.";
                    return View(info);
                }
                //facility

                return RedirectToAction("ViewCards");
            }
        }
        #endregion

        #region Locations
        public ActionResult ViewLocations()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(service.GetLocations());
            }
        }

        public ActionResult AddLocation()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(new Location());
            }
        }

        [HttpPost]
        public ActionResult AddLocation(Location info)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                if (string.IsNullOrEmpty(info.LocationName) || string.IsNullOrWhiteSpace(info.LocationName) || info.LocationName.Length > 20)
                {
                    ViewBag.Msg = "Location name is required and must be less than 20 characters.";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.Description) || string.IsNullOrWhiteSpace(info.Description) || info.Description.Length > 100)
                {
                    ViewBag.Msg = "Description is required and must be less than 100 characters.";
                    return View(info);
                }
                if (!service.AddLocation(info))
                {
                    ViewBag.Msg = "There was a problem saving that location, please check your connection and try again or contact your systems administrator.";
                    return View(info);
                }

                return RedirectToAction("ViewLocations");
            }
        }

        public ActionResult EditLocation(int id)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(service.GetLocation(id));
            }
        }

        [HttpPost]
        public ActionResult EditLocation(Location info)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                if (string.IsNullOrEmpty(info.LocationName) || string.IsNullOrWhiteSpace(info.LocationName) || info.LocationName.Length > 20)
                {
                    ViewBag.Msg = "Location name is required and must be less than 20 characters.";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.Description) || string.IsNullOrWhiteSpace(info.Description) || info.Description.Length > 100)
                {
                    ViewBag.Msg = "Description is required and must be less than 100 characters.";
                    return View(info);
                }
                if (!service.EditLocation(info))
                {
                    ViewBag.Msg = "There was a problem editing that location, please check your connection and try again or contact your systems administrator.";
                    return View(info);
                }

                return RedirectToAction("ViewLocations");
            }
        }
        #endregion

        #region Shifts
        public ActionResult ViewShifts()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(service.GetShifts());
            }
        }

        public ActionResult AddShift()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.RoundRules = roundRules;
                ViewBag.YesNo = yesNo;
                Shift info = new Shift()
                {
                    ShiftNo = service.GetNextShiftNo()
                };

                return View(info);
            }
        }

        [HttpPost]
        public ActionResult AddShift(Shift info)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.RoundRules = roundRules;
                ViewBag.YesNo = yesNo;

                #region Validation
                if (service.ValidatShiftNo(info.ShiftNo) > 0)
                {
                    ViewBag.Msg = "Shift Number is already in use, please try another.";
                    return View(info);
                }
                if(info.ShiftNo <= 0 || info.ShiftNo > 10000)
                {
                    ViewBag.Msg = "Shift Number is invalid, please try again.";
                    return View(info);
                }
                if(string.IsNullOrEmpty(info.Name) || string.IsNullOrWhiteSpace(info.Name) || info.Name.Length > 15)
                {
                    ViewBag.Msg = "Name is required and cannot be more than 15 characters.";
                    return View(info);
                }
                if (info.No_In_Before.HasValue)
                {
                    if(info.No_In_Before.Value < 0 || info.No_In_Before.Value > 240000)
                    {
                        ViewBag.Msg = "Time cannot be a negative number or more than 24 hours!";
                        return View(info);
                    }
                }
                if (info.Rnd_DayIn_To.HasValue)
                {
                    if (info.Rnd_DayIn_To.Value < 0 || info.Rnd_DayIn_To.Value > 240000)
                    {
                        ViewBag.Msg = "Time cannot be a negative number or more than 24 hours!";
                        return View(info);
                    }
                }
                if (info.No_Out_After.HasValue)
                {
                    if (info.No_Out_After.Value < 0 || info.No_Out_After.Value > 240000)
                    {
                        ViewBag.Msg = "Time cannot be a negative number or more than 24 hours!";
                        return View(info);
                    }
                }
                if (info.Rnd_DayOut_To.HasValue)
                {
                    if (info.Rnd_DayOut_To.Value < 0 || info.Rnd_DayOut_To.Value > 240000)
                    {
                        ViewBag.Msg = "Time cannot be a negative number or more than 24 hours!";
                        return View(info);
                    }
                }
                if (info.Lunch_Start.HasValue)
                {
                    if (info.Lunch_Start.Value < 0 || info.Lunch_Start.Value > 240000)
                    {
                        ViewBag.Msg = "Time cannot be a negative number or more than 24 hours!";
                        return View(info);
                    }
                }
                if (info.Out_To_Lunch.HasValue)
                {
                    if (info.Out_To_Lunch.Value < 0 || info.Out_To_Lunch.Value > 240000)
                    {
                        ViewBag.Msg = "Time cannot be a negative number or more than 24 hours!";
                        return View(info);
                    }
                }
                if (info.Lunch_End.HasValue)
                {
                    if (info.Lunch_End.Value < 0 || info.Lunch_End.Value > 240000)
                    {
                        ViewBag.Msg = "Time cannot be a negative number or more than 24 hours!";
                        return View(info);
                    }
                }
                if (info.In_From_Lunch.HasValue)
                {
                    if (info.In_From_Lunch.Value < 0 || info.In_From_Lunch.Value > 240000)
                    {
                        ViewBag.Msg = "Time cannot be a negative number or more than 24 hours!";
                        return View(info);
                    }
                }
                if (info.Supper_Start.HasValue)
                {
                    if (info.Supper_Start.Value < 0 || info.Supper_Start.Value > 240000)
                    {
                        ViewBag.Msg = "Time cannot be a negative number or more than 24 hours!";
                        return View(info);
                    }
                }
                if (info.Out_To_Supper.HasValue)
                {
                    if (info.Out_To_Supper.Value < 0 || info.Out_To_Supper.Value > 240000)
                    {
                        ViewBag.Msg = "Time cannot be a negative number or more than 24 hours!";
                        return View(info);
                    }
                }
                if (info.Supper_End.HasValue)
                {
                    if (info.Supper_End.Value < 0 || info.Supper_End.Value > 240000)
                    {
                        ViewBag.Msg = "Time cannot be a negative number or more than 24 hours!";
                        return View(info);
                    }
                }
                if (info.In_From_Supper.HasValue)
                {
                    if (info.In_From_Supper.Value < 0 || info.In_From_Supper.Value > 240000)
                    {
                        ViewBag.Msg = "Time cannot be a negative number or more than 24 hours!";
                        return View(info);
                    }
                }
                if (info.OT_After.HasValue)
                {
                    if (info.OT_After.Value < 0)
                    {
                        ViewBag.Msg = "Time cannot be a negative number!";
                        return View(info);
                    }
                }
                if (info.Lunch_After.HasValue)
                {
                    if (info.Lunch_After.Value < 0)
                    {
                        ViewBag.Msg = "Time cannot be a negative number!";
                        return View(info);
                    }
                }
                if (info.DAYOUT_AFTER.HasValue)
                {
                    if (info.DAYOUT_AFTER.Value < 0)
                    {
                        ViewBag.Msg = "Time cannot be a negative number!";
                        return View(info);
                    }
                }
                #endregion

                if (!service.AddShift(info))
                {
                    ViewBag.Msg = "There was a problem saving that shift, please check your conneciton and try again or contact your system administrator.";
                    return View(info);
                }

                return RedirectToAction("ViewShifts");
            }
        }

        public ActionResult EditShift(int shiftNo)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.RoundRules = roundRules;
                ViewBag.YesNo = yesNo;

                return View(service.GetShift(shiftNo));
            }
        }

        [HttpPost]
        public ActionResult EditShift(Shift info)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.RoundRules = roundRules;
                ViewBag.YesNo = yesNo;

                #region Validation
                if (info.ShiftNo <= 0 || info.ShiftNo > 10000)
                {
                    ViewBag.Msg = "Shift Number is invalid, please try again.";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.Name) || string.IsNullOrWhiteSpace(info.Name) || info.Name.Length > 15)
                {
                    ViewBag.Msg = "Name is required and cannot be more than 15 characters.";
                    return View(info);
                }
                if (info.No_In_Before.HasValue)
                {
                    if (info.No_In_Before.Value < 0 || info.No_In_Before.Value > 240000)
                    {
                        ViewBag.Msg = "Time cannot be a negative number or more than 24 hours!";
                        return View(info);
                    }
                }
                if (info.Rnd_DayIn_To.HasValue)
                {
                    if (info.Rnd_DayIn_To.Value < 0 || info.Rnd_DayIn_To.Value > 240000)
                    {
                        ViewBag.Msg = "Time cannot be a negative number or more than 24 hours!";
                        return View(info);
                    }
                }
                if (info.No_Out_After.HasValue)
                {
                    if (info.No_Out_After.Value < 0 || info.No_Out_After.Value > 240000)
                    {
                        ViewBag.Msg = "Time cannot be a negative number or more than 24 hours!";
                        return View(info);
                    }
                }
                if (info.Rnd_DayOut_To.HasValue)
                {
                    if (info.Rnd_DayOut_To.Value < 0 || info.Rnd_DayOut_To.Value > 240000)
                    {
                        ViewBag.Msg = "Time cannot be a negative number or more than 24 hours!";
                        return View(info);
                    }
                }
                if (info.Lunch_Start.HasValue)
                {
                    if (info.Lunch_Start.Value < 0 || info.Lunch_Start.Value > 240000)
                    {
                        ViewBag.Msg = "Time cannot be a negative number or more than 24 hours!";
                        return View(info);
                    }
                }
                if (info.Out_To_Lunch.HasValue)
                {
                    if (info.Out_To_Lunch.Value < 0 || info.Out_To_Lunch.Value > 240000)
                    {
                        ViewBag.Msg = "Time cannot be a negative number or more than 24 hours!";
                        return View(info);
                    }
                }
                if (info.Lunch_End.HasValue)
                {
                    if (info.Lunch_End.Value < 0 || info.Lunch_End.Value > 240000)
                    {
                        ViewBag.Msg = "Time cannot be a negative number or more than 24 hours!";
                        return View(info);
                    }
                }
                if (info.In_From_Lunch.HasValue)
                {
                    if (info.In_From_Lunch.Value < 0 || info.In_From_Lunch.Value > 240000)
                    {
                        ViewBag.Msg = "Time cannot be a negative number or more than 24 hours!";
                        return View(info);
                    }
                }
                if (info.Supper_Start.HasValue)
                {
                    if (info.Supper_Start.Value < 0 || info.Supper_Start.Value > 240000)
                    {
                        ViewBag.Msg = "Time cannot be a negative number or more than 24 hours!";
                        return View(info);
                    }
                }
                if (info.Out_To_Supper.HasValue)
                {
                    if (info.Out_To_Supper.Value < 0 || info.Out_To_Supper.Value > 240000)
                    {
                        ViewBag.Msg = "Time cannot be a negative number or more than 24 hours!";
                        return View(info);
                    }
                }
                if (info.Supper_End.HasValue)
                {
                    if (info.Supper_End.Value < 0 || info.Supper_End.Value > 240000)
                    {
                        ViewBag.Msg = "Time cannot be a negative number or more than 24 hours!";
                        return View(info);
                    }
                }
                if (info.In_From_Supper.HasValue)
                {
                    if (info.In_From_Supper.Value < 0 || info.In_From_Supper.Value > 240000)
                    {
                        ViewBag.Msg = "Time cannot be a negative number or more than 24 hours!";
                        return View(info);
                    }
                }
                if (info.OT_After.HasValue)
                {
                    if (info.OT_After.Value < 0)
                    {
                        ViewBag.Msg = "Time cannot be a negative number!";
                        return View(info);
                    }
                }
                if (info.Lunch_After.HasValue)
                {
                    if (info.Lunch_After.Value < 0)
                    {
                        ViewBag.Msg = "Time cannot be a negative number!";
                        return View(info);
                    }
                }
                if (info.DAYOUT_AFTER.HasValue)
                {
                    if (info.DAYOUT_AFTER.Value < 0)
                    {
                        ViewBag.Msg = "Time cannot be a negative number!";
                        return View(info);
                    }
                }
                #endregion

                if (!service.EditShift(info))
                {
                    ViewBag.Msg = "There was a problem saving that shift, please check your conneciton and try again or contact your system administrator.";
                    return View(info);
                }

                return RedirectToAction("ViewShifts");
            }
        }
        #endregion

        #region Supervisors
        public ActionResult ViewSupervisors()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View(service.GetSupervisors());
            }
        }

        public ActionResult DemoteSupervisor(int id)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                service.DemoteSupervisor(id);

                return RedirectToAction("ViewSupervisors");
            }
        }

        public ActionResult AddSupervisor()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.Emps = service.GetEmployees();

                return View();
            }
        }

        [HttpPost]
        public ActionResult AddSupervisor(int emplNo)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.Emps = service.GetEmployees();

                service.CreateSupervisor(emplNo);

                return RedirectToAction("ViewSupervisors");
            }
        }
        #endregion

        #region Private Methods
        public List<string> ValidateNewFunction(Function info)
        {
            List<string> errMsg = new List<string>();

            if (info.FunctionNo <= 0)
                errMsg.Add("Function Number is required and cannot be a negative.");

            if (service.ValidateFunctionNo(info.FunctionNo) > 0)
                errMsg.Add("Function Number is already in use, please try another.");

            if (string.IsNullOrEmpty(info.Description) || string.IsNullOrWhiteSpace(info.Description) || info.Description.Length > 20)
                errMsg.Add("Description is required and must be less than 20 characters!");

            if (errMsg.Count == 0)
                if (!service.AddFunction(info))
                    errMsg.Add("There was a problem saving that Function, please check your connection and try again or contact your system administrator.");

            return errMsg;
        }

        public List<string> ValidateExistingFunction(Function info)
        {
            List<string> errMsg = new List<string>();

            if (info.FunctionNo <= 0)
                errMsg.Add("Function Number is required and cannot be a negative.");

            if (string.IsNullOrEmpty(info.Description) || string.IsNullOrWhiteSpace(info.Description) || info.Description.Length > 20)
                errMsg.Add("Description is required and must be less than 20 characters!");

            if (errMsg.Count == 0)
                if (!service.EditFunction(info))
                    errMsg.Add("There was a problem editing that Function, please check your connection and try again or contact your system administrator.");

            return errMsg;
        }

        public List<string> ValidateNewDepartment(Department info)
        {
            List<string> errMsg = new List<string>();

            if (info.DepartmentNo <= 0)
                errMsg.Add("Department Number is required and cannot be a negative.");

            if (service.ValidateDepartmentNo(info.DepartmentNo) > 0)
                errMsg.Add("Department Number is already in use, please try another.");

            if (string.IsNullOrEmpty(info.Descript) || string.IsNullOrWhiteSpace(info.Descript) || info.Descript.Length > 20)
                errMsg.Add("Description is required and must be less than 20 characters!");

            if (errMsg.Count == 0)
                if (!service.AddDepartment(info))
                    errMsg.Add("There was a problem saving that Department, please check your connection and try again or contact your system administrator.");

            return errMsg;
        }

        public List<string> ValidateExistingDepartment(Department info)
        {
            List<string> errMsg = new List<string>();

            if (info.DepartmentNo <= 0)
                errMsg.Add("Department Number is required and cannot be a negative.");

            if (string.IsNullOrEmpty(info.Descript) || string.IsNullOrWhiteSpace(info.Descript) || info.Descript.Length > 20)
                errMsg.Add("Description is required and must be less than 20 characters!");

            if (errMsg.Count == 0)
                if (!service.EditDepartment(info))
                    errMsg.Add("There was a problem editing that Department, please check your connection and try again or contact your system administrator.");

            return errMsg;
        }

        public List<string> ValidateNewPayRate(PayRate info)
        {
            List<string> errMsg = new List<string>();

            if (string.IsNullOrEmpty(info.PayCode) || string.IsNullOrWhiteSpace(info.PayCode) || info.PayCode.Length > 6)
                errMsg.Add("Pay Code is required and must be less than 6 characters!");

            if (service.ValidatePayCode(info.PayCode) > 0)
                errMsg.Add("Pay Code is already in use, please try another.");

            if (info.Wage < 0)
                errMsg.Add("Wage is required and must be a positive and valid number.");

            if (errMsg.Count == 0)
                if (!service.AddPayRate(info))
                    errMsg.Add("There was a problem saving that Pay Rate, please check your connection and try again or contact your system administrator.");

            return errMsg;
        }

        public List<string> ValidateExistingPayRate(PayRate info)
        {
            List<string> errMsg = new List<string>();

            if (string.IsNullOrEmpty(info.PayCode) || string.IsNullOrWhiteSpace(info.PayCode) || info.PayCode.Length > 6)
                errMsg.Add("Pay Code is required and must be less than 6 characters!");

            if (info.Wage <= 0)
                errMsg.Add("Wage is required and must be a positive and valid number.");

            if (errMsg.Count == 0)
                if (!service.EditPayRate(info))
                    errMsg.Add("There was a problem editing that Pay Rate, please check your connection and try again or contact your system administrator.");

            return errMsg;
        }
        #endregion
    }
}
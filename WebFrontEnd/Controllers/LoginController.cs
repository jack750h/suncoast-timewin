using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebFrontEnd.Controllers
{
    public class LoginController : Controller
    {
        private readonly LoginService loginService = new LoginService();

        public ActionResult Index()
        {
            try
            {
                Session["LastLoggedIn"] = null;
                Session["Username"] = null;
                Session["Access"] = null;
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Msg = ex.ToString();
                return View();
            }
        }

        [HttpPost]
        public ActionResult Index(string userID, string password)
        {
            try
            {
                if (userID == string.Empty || password == string.Empty)
                {
                    ViewBag.Msg = "Fields cannot be empty.";
                    return View();
                }
                Login log = loginService.ValidateUser(userID, password);
                if (log == null)
                {
                    ViewBag.Msg = "Account not found or username or password is incorrect, please try again.";
                    return View();
                }
                else
                {
                    Session["Username"] = log.Username;
                    Session["Access"] = log.Access;
                    Session["LastLoggedIn"] = log.LastLoggedIn;
                    loginService.UpdateLoginTime(log.ID);
                    return RedirectToAction("Index", "Home");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Msg = ex.ToString();
                return View();
            }
        }

        public ActionResult Permission()
        {
            return View();
        }
    }
}
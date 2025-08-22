using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Crudmvc5.Models;
namespace Crudmvc5.Controllers
{
    public class EmpsController : Controller
    {
        DbLogic _db = new DbLogic();




        [HttpGet]
        public ActionResult Index()
        {
            return View(_db.GetEmp());
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(EmpModel obj)
        {
            if(ModelState.IsValid)
            {
                _db.AddEmp(obj);
                ViewBag.message = "Saved";
            }
            return View();
        }
    }
}
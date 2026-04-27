using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TrailA.Models;
using TrailA.Repo.INterfac;
using TrailA.VM;

namespace TrailA.Controllers
{
    public class DriverController : Controller
    {
        // GET: DriverController
        private readonly IDriver _db;
        private readonly IUserr _u;
        public DriverController(IDriver db, IUserr u)
        {
            _db = db;
            _u = u;
        }
        public ActionResult Index()
        {

            return View(_db.GetAll());
        }

        // GET: DriverController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: DriverController/Create
        public ActionResult Create()
        {
            var i = new DriverVM
            {
                Users = _u.GetAll()


            };
            return View(i);
        }

        // POST: DriverController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(DriverVM vm)
        {
       
                var i = new Driver
                {
                    Status = "Available",
                    CreatedByUserId = vm.CreatedByUserId,
                    DriverId = vm.DriverId,
                    LiceneNumber = vm.LiceneNumber,
                    Name = vm.Name,
                    Phone = vm.Phone,


                };
                _db.AddDriver(i);
                return RedirectToAction(nameof(Index));
            }
        
        // GET: DriverController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: DriverController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: DriverController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: DriverController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}

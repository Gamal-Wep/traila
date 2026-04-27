using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TrailA.Models;
using TrailA.Repo.INterfac;
using TrailA.VM;

namespace TrailA.Controllers
{
    public class VehicleTypesController : Controller
    {
        private readonly IVehicleType _db;
        private readonly IUserr _u;

        public VehicleTypesController (IVehicleType db, IUserr u)
        {
            _db = db;
            _u = u;
        }


        // GET: VehicleTypesController
        public ActionResult Index()
        {
            return View(_db.getall());
        }

        // GET: VehicleTypesController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: VehicleTypesController/Create
        public ActionResult Create()
        {
            var i = new VehicleTypeVM
            {
                Users = _u.GetAll()

            };
            return View(i);
        }

        // POST: VehicleTypesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(VehicleTypeVM vm)
        {
            var i = new VehicleType    { 
            BaseFare = vm.BaseFare,
            CreatedByUserId = vm.CreatedByUserId,
            Name = vm.Name,

            };
            _db.Add(i);
            return RedirectToAction(nameof(Index));

        }

        // GET: VehicleTypesController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: VehicleTypesController/Edit/5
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

        // GET: VehicleTypesController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: VehicleTypesController/Delete/5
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

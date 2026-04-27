using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TrailA.Models;
using TrailA.Repo.INterfac;
using TrailA.VM;

namespace TrailA.Controllers
{
    public class RideController : Controller
    {
        
        private readonly IRide _db;
        private readonly IUserr _u;
        private readonly IVehicleType _V;
        private readonly IDriver _D;
        public RideController(IRide db, IUserr u, IVehicleType v, IDriver d)
        {
            _db = db;
            _u = u;
            _V = v;
            _D = d;
        }

        // GET: RideController
        public ActionResult Index()
        {
            return View(_db.GetAll());
        }

        // GET: RideController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: RideController/Create
        public ActionResult Create()
        {
            var i = new RideVM
            {
                Users=_u.GetAll(),
                VehicleTypes=_V.getall(),
                Drivers=_D.GetAll(),


            };
            return View(i);
        }

        // POST: RideController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(RideVM vm)
        {
            var i = new Ride
            {
                Stuts = vm.Stuts,
                DriverId = vm.DriverId,
                DropofLocation = vm.DropofLocation,
                Fare = vm.Fare,
                PickupLocation = vm.PickupLocation,
                RideDateTime = vm.RideDateTime,
                VehicleTypeId = vm.VehicleTypeId,
                UserId = vm.UserId,
               

            };
            _D.GetById(vm.DriverId).Status = "Busy";
            _db.Add(i);
            _D.Saved();
            return RedirectToAction("Index");
           

        }

        // GET: RideController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: RideController/Edit/5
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

        // GET: RideController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: RideController/Delete/5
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

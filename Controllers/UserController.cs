using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TrailA.Models;
using TrailA.Repo.INterfac;

namespace TrailA.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserr _db;
        // GET: UserController
    
        public UserController(IUserr db)
        {
            _db = db;
        }
        public ActionResult Index(string Em)
        {
            var i = _db.Serche(Em);

            var get = _db.GetAll();

            return View(nameof(Index),i);
        }

        // GET: UserController/Details/5
        public ActionResult Details(int id)
        {
            var i = _db.GetById(id);
            return View(i);
        }

        // GET: UserController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: UserController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(User c)
        {
           _db.Add  (c);
            return RedirectToAction(nameof(Index));

        }

        // GET: UserController/Edit/5
        public ActionResult Edit(int id)
        {

            var i = _db.GetById(id);
            return View(i);
        }

        // POST: UserController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(User u )
        {
            _db.Edit(u);
            return RedirectToAction(nameof(Index));

        }

        // GET: UserController/Delete/5
        [HttpGet]
        public ActionResult Delete(int id)
        {
            var i = _db.GetById(id);

            if (i == null)
            {
                return NotFound();

            }

            return View(i);
        }

        // POST: UserController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete2(User user)
        {
           _db.Remove(user);
            return RedirectToAction(nameof(Index));


        }
    }
}

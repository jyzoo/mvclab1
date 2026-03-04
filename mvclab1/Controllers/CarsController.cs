using Microsoft.AspNetCore.Mvc;
using MvcLab1.Models;
using MvcLab1.Repositories;

namespace MvcLab1.Controllers
{
    public class CarsController : Controller
    {
        private readonly ICarRepository _repository;

        public CarsController(ICarRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            var cars = _repository.GetAll();
            return View(cars);
        }

        public IActionResult Details(int id)
        {
            var car = _repository.GetById(id);

            if (car == null)
                return NotFound();

            return View(car);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Car car)
        {
            if (ModelState.IsValid)
            {
                _repository.Add(car);
                return RedirectToAction(nameof(Index));
            }

            return View(car);
        }

        public IActionResult Edit(int id)
        {
            var car = _repository.GetById(id);

            if (car == null)
                return NotFound();

            return View(car);
        }

        [HttpPost]
        public IActionResult Edit(Car car)
        {
            if (ModelState.IsValid)
            {
                _repository.Update(car);
                return RedirectToAction(nameof(Index));
            }

            return View(car);
        }

        public IActionResult Delete(int id)
        {
            var car = _repository.GetById(id);

            if (car == null)
                return NotFound();

            return View(car);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            _repository.Delete(id);

            return RedirectToAction(nameof(Index));
        }
    }
}
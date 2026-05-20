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
        // ================= LINQ =================

        // GET: /Cars/ByPrice
        public IActionResult ByPrice(
            decimal min = 0,
            decimal max = 10000000)
        {
            var cars =
                _repository.GetCarsByPriceRange(
                    min,
                    max);

            return View(cars);
        }

        // GET: /Cars/TopExpensive
        public IActionResult TopExpensive(
            int count = 5)
        {
            var cars =
                _repository.GetTopExpensiveCars(count);

            return View(cars);
        }

        // GET: /Cars/Search
        public IActionResult Search(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
            {
                return RedirectToAction(nameof(Index));
            }

            var cars =
                _repository.SearchCars(term);

            return View(cars);
        }

        // GET: /Cars/Statistics
        public IActionResult Statistics()
        {
            var cars = _repository.GetAll();

            var stats =
                new CarsStatisticsViewModel
                {
                    AveragePrice =
                        _repository.GetAveragePrice(),

                    Brands = cars
                        .GroupBy(c => c.Brand)
                        .Select(g =>
                            new CarBrandStatViewModel
                            {
                                Brand = g.Key,

                                Count = g.Count(),

                                AveragePrice =
                                    g.Average(c => c.Price)
                            })
                };

            return View(stats);
        }

        // GET: /Cars/GroupedByBrand
        public IActionResult GroupedByBrand()
        {
            var cars = _repository.GetAll();

            return View(cars);
        }

        // GET: /Cars/Paginated
        public IActionResult Paginated(
            int page = 1,
            int pageSize = 5)
        {
            var cars =
                _repository.GetCarsWithPagination(
                    page,
                    pageSize);

            var totalPages =
                _repository.GetTotalPages(pageSize);

            ViewBag.CurrentPage = page;

            ViewBag.TotalPages = totalPages;

            return View(cars);
        }
    }

}
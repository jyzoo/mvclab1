using MvcLab1.Data;
using MvcLab1.Models;

namespace MvcLab1.Repositories
{
    public class EfCarRepository : ICarRepository
    {
        private readonly AppDbContext _context;

        public EfCarRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Car> GetAll()
        {
            return _context.Cars.ToList();
        }

        public Car? GetById(int id)
        {
            return _context.Cars.Find(id);
        }

        public void Add(Car car)
        {
            _context.Cars.Add(car);
            _context.SaveChanges();
        }

        public void Update(Car car)
        {
            _context.Cars.Update(car);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var car = _context.Cars.Find(id);

            if (car != null)
            {
                _context.Cars.Remove(car);
                _context.SaveChanges();
            }
        }

        public IEnumerable<Car> GetAvailable()
        {
            return _context.Cars
                .Where(c => c.IsAvailable)
                .ToList();
        }
        // ================= LINQ =================

        // Фильтр по цене
        public IEnumerable<Car>
            GetCarsByPriceRange(
                decimal minPrice,
                decimal maxPrice) =>

            _context.Cars
                .Where(c =>
                    c.Price >= minPrice &&
                    c.Price <= maxPrice)
                .OrderBy(c => c.Price)
                .ToList();

        // Топ дорогих
        public IEnumerable<Car>
            GetTopExpensiveCars(int count) =>

            _context.Cars
                .OrderByDescending(c => c.Price)
                .Take(count)
                .ToList();

        // Поиск
        public IEnumerable<Car>
            SearchCars(string searchTerm) =>

            _context.Cars
                .Where(c =>
                    c.Brand.Contains(searchTerm) ||
                    c.Model.Contains(searchTerm) ||
                    c.Color.Contains(searchTerm))
                .OrderBy(c => c.Brand)
                .ToList();

        // Средняя цена
        public decimal GetAveragePrice() =>

            _context.Cars
                .Average(c => c.Price);

        // Группировка
        public IEnumerable<IGrouping<string, Car>>
            GetCarsGroupedByBrand() =>

            _context.Cars
                .GroupBy(c => c.Brand)
                .OrderBy(g => g.Key)
                .ToList();

        // Пагинация
        public IEnumerable<Car>
            GetCarsWithPagination(
                int page,
                int pageSize) =>

            _context.Cars
                .OrderBy(c => c.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

        // Количество страниц
        public int GetTotalPages(int pageSize)
        {
            var totalCount =
                _context.Cars.Count();

            return (int)Math.Ceiling(
                totalCount / (double)pageSize);
        }
    }

}
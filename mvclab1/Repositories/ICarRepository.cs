using MvcLab1.Models;

namespace MvcLab1.Repositories
{
    public interface ICarRepository
    {
        IEnumerable<Car> GetAll();

        Car? GetById(int id);

        void Add(Car car);

        void Update(Car car);

        void Delete(int id);

        IEnumerable<Car> GetAvailable();

        // ================= LINQ =================

        // Фильтр по цене
        IEnumerable<Car> GetCarsByPriceRange(
            decimal minPrice,
            decimal maxPrice);

        // Топ дорогих
        IEnumerable<Car> GetTopExpensiveCars(
            int count);

        // Поиск
        IEnumerable<Car> SearchCars(
            string searchTerm);

        // Средняя цена
        decimal GetAveragePrice();

        // Группировка
        IEnumerable<IGrouping<string, Car>>
            GetCarsGroupedByBrand();

        // Пагинация
        IEnumerable<Car> GetCarsWithPagination(
            int page,
            int pageSize);

        // Количество страниц
        int GetTotalPages(int pageSize);
    }
}
using MvcLab1.Models;

namespace MvcLab1.Repositories
{
    public interface IProductRepository
    {
        // CRUD
        IEnumerable<Product> GetAll();

        Product? GetById(int id);

        void Add(Product product);

        void Update(Product product);

        void Delete(int id);

        IEnumerable<Product> GetByCategory(string category);

        IEnumerable<Product> GetInStock();

        // ================= LINQ =================

        // Фильтр по цене
        IEnumerable<Product> GetProductsByPriceRange(
            decimal minPrice,
            decimal maxPrice);

        // Топ дорогих
        IEnumerable<Product> GetTopExpensiveProducts(int count);

        // Поиск
        IEnumerable<Product> SearchProducts(string searchTerm);

        // Статистика
        decimal GetAveragePrice();

        int GetTotalCount();

        (decimal MinPrice, decimal MaxPrice)
            GetPriceRange();

        bool AnyInCategory(string category);

        // Группировка
        IEnumerable<IGrouping<string, Product>>
            GetProductsGroupedByCategory();

        // Пагинация
        IEnumerable<Product>
            GetProductsWithPagination(
                int page,
                int pageSize);

        int GetTotalPages(int pageSize);

        // ================= ASYNC =================

        Task<IEnumerable<Product>> GetAllAsync();

        Task<Product?> GetByIdAsync(int id);

        Task<IEnumerable<Product>>
            GetProductsByPriceRangeAsync(
                decimal minPrice,
                decimal maxPrice);

        Task<decimal> GetAveragePriceAsync();

        Task<int> GetTotalCountAsync();

        Task<IEnumerable<IGrouping<string, Product>>>
            GetProductsGroupedByCategoryAsync();
    }
}
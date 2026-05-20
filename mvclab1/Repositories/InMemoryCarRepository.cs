using MvcLab1.Models;

namespace MvcLab1.Repositories
{
    public class InMemoryCarRepository : ICarRepository
    {
        private readonly List<Car> _cars;
        private int _nextId = 1;

        public InMemoryCarRepository()
        {
            _cars = new List<Car>();
            SeedData();
        }

        private void SeedData()
        {
            Add(new Car
            {
                Brand = "Toyota",
                Model = "Camry",
                Year = 2020,
                Price = 2500000,
                EngineVolume = 2.5m,
                Color = "Black",
                IsAvailable = true
            });

            Add(new Car
            {
                Brand = "BMW",
                Model = "X5",
                Year = 2022,
                Price = 6500000,
                EngineVolume = 3.0m,
                Color = "White",
                IsAvailable = true
            });

            Add(new Car
            {
                Brand = "Lada",
                Model = "Vesta",
                Year = 2021,
                Price = 1200000,
                EngineVolume = 1.6m,
                Color = "Red",
                IsAvailable = false
            });
        }

        public IEnumerable<Car> GetAll() => _cars;

        public Car? GetById(int id) =>
            _cars.FirstOrDefault(c => c.Id == id);

        public void Add(Car car)
        {
            car.Id = _nextId++;
            _cars.Add(car);
        }

        public void Update(Car car)
        {
            var existing = GetById(car.Id);

            if (existing != null)
            {
                existing.Brand = car.Brand;
                existing.Model = car.Model;
                existing.Year = car.Year;
                existing.Price = car.Price;
                existing.EngineVolume = car.EngineVolume;
                existing.Color = car.Color;
                existing.IsAvailable = car.IsAvailable;
            }
        }

        public void Delete(int id)
        {
            var car = GetById(id);

            if (car != null)
                _cars.Remove(car);
        }

        public IEnumerable<Car> GetAvailable()
        {
            return _cars.Where(c => c.IsAvailable);
        }
    }
}
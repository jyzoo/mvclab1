namespace MvcLab1.Models
{
    public class CarsStatisticsViewModel
    {
        public decimal AveragePrice { get; set; }

        public IEnumerable<CarBrandStatViewModel>
            Brands
        { get; set; }
                = new List<CarBrandStatViewModel>();
    }

    public class CarBrandStatViewModel
    {
        public string Brand { get; set; }

        public int Count { get; set; }

        public decimal AveragePrice { get; set; }
    }
}
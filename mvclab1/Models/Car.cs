using System.ComponentModel.DataAnnotations;

namespace MvcLab1.Models
{
    public class Car
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Марка обязательна")]
        [StringLength(50)]
        [Display(Name = "Марка")]
        public string Brand { get; set; } = string.Empty;

        [Required(ErrorMessage = "Модель обязательна")]
        [StringLength(50)]
        [Display(Name = "Модель")]
        public string Model { get; set; } = string.Empty;

        [Range(1900, 2100, ErrorMessage = "Год должен быть от 1900")]
        [Display(Name = "Год выпуска")]
        public int Year { get; set; }

        [Range(10000, 100000000, ErrorMessage = "Цена должна быть от 10000")]
        [Display(Name = "Цена")]
        public decimal Price { get; set; }

        [Range(0.5, 8.0, ErrorMessage = "Объем двигателя от 0.5 до 8.0")]
        [Display(Name = "Объем двигателя")]
        public decimal EngineVolume { get; set; }

        [Display(Name = "Цвет")]
        public string Color { get; set; } = string.Empty;

        [Display(Name = "В наличии")]
        public bool IsAvailable { get; set; }

        public int GetAge()
        {
            return DateTime.Now.Year - Year;
        }
    }
}
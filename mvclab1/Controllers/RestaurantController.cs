using Microsoft.AspNetCore.Mvc;

namespace MvcLab1.Controllers
{
	// Атрибутная маршрутизация
	[Route("restaurant")]
	public class RestaurantController : Controller
	{
		// 1️⃣ Меню ресторана
		[Route("menu")]
		public IActionResult Menu()
		{
			ViewData["Title"] = "Меню ресторана";

			ViewBag.Categories = new string[]
			{
				"Салаты",
				"Горячие блюда",
				"Десерты",
				"Напитки"
			};

			return View();
		}

		// 2️⃣ Информация о блюде
		[Route("dish/{dishId:int}")]
		public IActionResult Dish(int dishId)
		{
			if (dishId < 1)
				return Content("Ошибка: неверный ID блюда");

			ViewData["Title"] = $"Блюдо #{dishId}";

			ViewBag.DishId = dishId;
			ViewBag.Name = $"Блюдо №{dishId}";
			ViewBag.Price = dishId * 250;
			ViewBag.Description = "Вкусное фирменное блюдо ресторана.";

			return View();
		}

		// 3️⃣ Форма бронирования
		[Route("booking")]
		public IActionResult TableBooking()
		{
			ViewData["Title"] = "Бронирование столика";
			return View();
		}
	}
}

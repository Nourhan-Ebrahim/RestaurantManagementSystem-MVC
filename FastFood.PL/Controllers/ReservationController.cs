using FastFood.BLL.DTOS;
using FastFood.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FastFood.PL.Controllers
{
    public class ReservationController : Controller
    {
        private readonly IReservationService _reservationService;

        public ReservationController(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }
        public IActionResult BookTable()
        {
            return View();
        }
        [HttpPost]
        public  async Task < IActionResult> BookTable(CreateReservationDTO createReservationDTO)
        {
            //server side validation
            if (ModelState.IsValid)
            {
                try
                {
                    int result = await _reservationService.CreateReservation(createReservationDTO);
                    if (result > 0)
                    {
                        return RedirectToAction("ReservationSuccess", createReservationDTO);

                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "An error occurred while processing your reservation.");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, "An error occurred while processing your reservation. Please try again later.");
                }
            }
            return View(createReservationDTO);

        }
        [HttpGet]
        public IActionResult ReservationSuccess(CreateReservationDTO model)
        {
            return View(model);

        }
    }
}

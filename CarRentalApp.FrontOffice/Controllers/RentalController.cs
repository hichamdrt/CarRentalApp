using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CarRentalApp.Core.Entities;
using CarRentalApp.Core.Interfaces;
using CarRentalApp.FrontOffice.Models;

namespace CarRentalApp.FrontOffice.Controllers
{
    [Authorize]
    public class RentalController : Controller
    {
        private readonly IVehicleService _vehicleService;
        private readonly IRentalService _rentalService;
        private readonly IClientService _clientService;

        public RentalController(IVehicleService vehicleService, IRentalService rentalService, IClientService clientService)
        {
            _vehicleService = vehicleService;
            _rentalService = rentalService;
            _clientService = clientService;
        }

        [HttpGet]
        public async Task<IActionResult> Book(int vehicleId)
        {
            var vehicle = await _vehicleService.GetByIdAsync(vehicleId);
            if (vehicle == null || vehicle.Status != Core.Enums.VehicleStatus.Available)
            {
                return NotFound();
            }

            var model = new BookRentalViewModel
            {
                VehicleId = vehicle.Id,
                VehicleBrand = vehicle.Brand,
                VehicleModel = vehicle.Model,
                PricePerDay = vehicle.VehicleType.BasePricePerDay,
                StartDate = DateTime.Today.AddDays(1),
                EndDate = DateTime.Today.AddDays(2)
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Book(BookRentalViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userEmail = User.Identity?.Name;
            if (string.IsNullOrEmpty(userEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            var client = await _clientService.GetByEmailAsync(userEmail);
            if (client == null)
            {
                // Should not happen if registered correctly, but handle gracefully
                return RedirectToAction("Login", "Account");
            }

            var rental = new Rental
            {
                VehicleId = model.VehicleId,
                ClientId = client.Id,
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                Status = Core.Enums.RentalStatus.Pending
            };

            try
            {
                await _rentalService.CreateRentalAsync(rental);
                return RedirectToAction("Confirmation", new { id = rental.Id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error booking vehicle: " + ex.Message);
                return View(model);
            }
        }

        public async Task<IActionResult> Confirmation(int id)
        {
            var rental = await _rentalService.GetByIdAsync(id);
            if (rental == null)
            {
                return NotFound();
            }
            return View(rental);
        }

        public async Task<IActionResult> MyRentals()
        {
            var userEmail = User.Identity?.Name;
            if (string.IsNullOrEmpty(userEmail)) return RedirectToAction("Login", "Account");

            var client = await _clientService.GetByEmailAsync(userEmail);
            if (client == null) return RedirectToAction("Login", "Account");

            var rentals = await _rentalService.GetByClientIdAsync(client.Id);
            return View(rentals);
        }
    }
}

using CarRental.Core.Entities;
using CarRental.Core.Enums;
using CarRental.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarRental.FrontOffice.Controllers;

public class VehicleController : Controller
{
    private readonly CarRentalDbContext _context;
    private readonly Core.Services.IPdfService _pdfService;
    private readonly Core.Services.IQrCodeService _qrCodeService;
    private readonly Core.Services.IEmailService _emailService;

    public VehicleController(CarRentalDbContext context, Core.Services.IPdfService pdfService, Core.Services.IQrCodeService qrCodeService, Core.Services.IEmailService emailService)
    {
        _context = context;
        _pdfService = pdfService;
        _qrCodeService = qrCodeService;
        _emailService = emailService;
    }

    public async Task<IActionResult> Index()
    {
        var vehicles = await _context.Vehicles
            .Include(v => v.VehicleType)
            .Where(v => v.IsAvailable)
            .ToListAsync();
        return View(vehicles);
    }

    public async Task<IActionResult> Details(int id)
    {
        var vehicle = await _context.Vehicles
            .Include(v => v.VehicleType)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (vehicle == null)
            return NotFound();

        return View(vehicle);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Book(int id)
    {
        var vehicle = await _context.Vehicles.FindAsync(id);
        if (vehicle == null) return NotFound();

        var model = new Models.BookingViewModel
        {
            VehicleId = vehicle.Id,
            VehicleName = $"{vehicle.Brand} {vehicle.Model}",
            DailyRate = vehicle.DailyRate,
            ImageUrl = vehicle.ImageUrl,
            StartDate = DateTime.Today.AddDays(1),
            EndDate = DateTime.Today.AddDays(3)
        };
        return View(model);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Book(Models.BookingViewModel model)
    {
        if (ModelState.IsValid)
        {
            if (model.EndDate <= model.StartDate)
            {
                ModelState.AddModelError("EndDate", "La date de fin doit être après la date de début.");
                return View(model);
            }

            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();

            int userId = int.Parse(userIdClaim.Value);
            int days = (model.EndDate - model.StartDate).Days;
            decimal total = days * model.DailyRate;

            var booking = new Booking
            {
                VehicleId = model.VehicleId,
                UserId = userId,
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                TotalPrice = total,
                Status = Core.Enums.BookingStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            // Envoi Email de confirmation de demande de location
            var userEmail = User.Identity?.Name;
            if (!string.IsNullOrEmpty(userEmail))
            {
                var emailBody = $@"
Bonjour,

Votre demande de location a été reçue avec succès !

📋 DÉTAILS DE LA RÉSERVATION
════════════════════════════════
🚗 Véhicule: {model.VehicleName}
📅 Date de début: {model.StartDate:dd/MM/yyyy}
📅 Date de fin: {model.EndDate:dd/MM/yyyy}
📆 Durée: {days} jour(s)
💰 Prix total: {total:C}
🔖 Numéro de réservation: #{booking.Id}

⏳ PROCHAINE ÉTAPE
════════════════════════════════
Veuillez procéder au paiement pour confirmer votre réservation.

Merci de votre confiance !
L'équipe CarRental
";
                await _emailService.SendEmailAsync(userEmail, "🚗 Demande de Location Reçue - CarRental", emailBody);
            }

            // Redirection vers le paiement
            return RedirectToAction("Payment", new { id = booking.Id });
        }
        return View(model);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Payment(int id)
    {
        var booking = await _context.Bookings
            .Include(b => b.Vehicle)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null) return NotFound();

        // Vérification que la résa appartient bien à l'utilisateur
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
        if (userIdClaim == null || booking.UserId != int.Parse(userIdClaim.Value)) return Unauthorized();

        if (booking.Status != Core.Enums.BookingStatus.Pending)
        {
            return RedirectToAction("Confirmation", new { id = booking.Id });
        }

        var model = new Models.PaymentViewModel
        {
            BookingId = booking.Id,
            Amount = booking.TotalPrice
        };
        return View(model);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProcessPayment(Models.PaymentViewModel model)
    {
        if (ModelState.IsValid)
        {
            var booking = await _context.Bookings
                .Include(b => b.Vehicle)
                .FirstOrDefaultAsync(b => b.Id == model.BookingId);

            if (booking == null) return NotFound();

            // Simulation Validation Carte
            // Ici, on accepte tout paiement

            // Mise à jour Statut
            booking.Status = Core.Enums.BookingStatus.Confirmed;
            await _context.SaveChangesAsync();

            // Envoi Email de confirmation de paiement
            var userEmail = User.Identity?.Name;
            if (!string.IsNullOrEmpty(userEmail))
            {
                int days = (booking.EndDate - booking.StartDate).Days;
                var emailBody = $@"
Bonjour,

🎉 FÉLICITATIONS ! Votre paiement a été accepté !

Votre réservation est maintenant CONFIRMÉE.

📋 RÉCAPITULATIF DE VOTRE RÉSERVATION
════════════════════════════════════════
🚗 Véhicule: {booking.Vehicle?.Brand} {booking.Vehicle?.Model}
📅 Date de début: {booking.StartDate:dd/MM/yyyy}
📅 Date de fin: {booking.EndDate:dd/MM/yyyy}
📆 Durée: {days} jour(s)
💳 Montant payé: {booking.TotalPrice:C}
🔖 Numéro de réservation: #{booking.Id}
✅ Statut: Confirmée

📍 RETRAIT DU VÉHICULE
════════════════════════════════════════
Présentez-vous à notre agence avec:
• Une pièce d'identité valide
• Votre permis de conduire
• Ce numéro de réservation: #{booking.Id}

Vous pouvez télécharger votre contrat de location depuis votre espace client.

Merci pour votre confiance !
L'équipe CarRental
";
                await _emailService.SendEmailAsync(userEmail, "✅ Paiement Confirmé - Réservation #{booking.Id} - CarRental", emailBody);
            }

            return RedirectToAction("Confirmation", new { id = booking.Id });
        }
        return View("Payment", model);
    }

    [Authorize]
    public IActionResult Confirmation(int id)
    {
        return View(id);
    }

    [Authorize]
    public async Task<IActionResult> DownloadContract(int id)
    {
        var booking = await _context.Bookings
            .Include(b => b.User)
            .Include(b => b.Vehicle)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null) return NotFound();

        var pdfBytes = _pdfService.GenerateContract(booking);
        return File(pdfBytes, "application/pdf", $"Contract-{booking.Id}.pdf");
    }

    [Authorize]
    public IActionResult QrCode(int id)
    {
        var qrContent = $"Booking: {id}\nDate: {DateTime.Now}";
        var qrBytes = _qrCodeService.GenerateQrCode(qrContent);
        return File(qrBytes, "image/png");
    }
}

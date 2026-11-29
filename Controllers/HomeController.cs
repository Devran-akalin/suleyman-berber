using Microsoft.AspNetCore.Mvc;
using Npgsql;
using SuleymanBerber.Data;
using SuleymanBerber.Models;

namespace SuleymanBerber.Controllers;

public sealed class HomeController(BookingRepository bookings) : Controller
{
    private static DateTime IstanbulNow => TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.UtcNow, "Europe/Istanbul");

    private async Task<IActionResult> Form(Booking booking)
    {
        var now = IstanbulNow;
        var occupied = await bookings.GetTimesAsync(booking.Date);
        ViewBag.MinDate = DateOnly.FromDateTime(now).ToString("yyyy-MM-dd");
        ViewBag.Slots = Enumerable.Range(0, 24)
            .Select(n => new TimeOnly(8, 0).AddMinutes(30 * n))
            .Where(t => booking.Date.ToDateTime(t) > now && !occupied.Contains(t))
            .Select(t => t.ToString("HH:mm")).ToList();
        return View("Index", booking);
    }

    [HttpGet]
    public Task<IActionResult> Index(DateOnly? day)
    {
        var today = DateOnly.FromDateTime(IstanbulNow);
        return Form(new Booking { Date = day >= today ? day.Value : today });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Book([Bind("CustomerName,Phone,Date,Time")] Booking booking)
    {
        if (booking.Date.ToDateTime(booking.Time) <= IstanbulNow)
            ModelState.AddModelError(nameof(booking.Date), "Gelecek bir gün ve saat seçin.");
        if (booking.Time.Hour is < 8 or >= 20 || booking.Time.Ticks % TimeSpan.FromMinutes(30).Ticks != 0)
            ModelState.AddModelError(nameof(booking.Time), "Listeden uygun bir saat seçin.");
        if (!ModelState.IsValid) return await Form(booking);
        try { await bookings.AddAsync(booking); }
        catch (PostgresException ex) when (ex.SqlState == "23505")
        {
            ModelState.AddModelError(nameof(booking.Time), "Bu saat az önce alındı. Başka bir saat seçin.");
            return await Form(booking);
        }
        TempData["BookingSuccess"] = $"{booking.Date:dd.MM.yyyy} günü {booking.Time:HH:mm} için talebin alındı.";
        return Redirect(Url.Action(nameof(Index)) + "#randevu");
    }
}

using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SuleymanBerber.Data;
using SuleymanBerber.Models;

namespace SuleymanBerber.Controllers;

public sealed class YonetimController(BookingRepository bookings, IConfiguration configuration) : Controller
{
    [HttpGet]
    public IActionResult Giris() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Giris(string password)
    {
        var expected = configuration["ADMIN_PASSWORD"];
        if (string.IsNullOrWhiteSpace(expected))
        {
            ModelState.AddModelError("", "Yönetim paneli için ADMIN_PASSWORD ortam değişkeni ayarlanmalı.");
            return View();
        }
        var submitted = System.Text.Encoding.UTF8.GetBytes(password ?? "");
        var configured = System.Text.Encoding.UTF8.GetBytes(expected);
        if (submitted.Length != configured.Length || !System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(submitted, configured))
        {
            ModelState.AddModelError("", "Şifre hatalı.");
            return View();
        }
        var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name, "Süleyman Berber")], CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    public async Task<IActionResult> Index() => View(await bookings.GetAllAsync());

    [Authorize, HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var booking = await bookings.FindAsync(id);
        return booking is null ? NotFound() : View(booking);
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(Booking booking)
    {
        if (booking.Status is not ("Bekliyor" or "Onaylandı" or "Tamamlandı")) ModelState.AddModelError(nameof(booking.Status), "Geçersiz durum.");
        if (booking.Date < DateOnly.FromDateTime(DateTime.Today)) ModelState.AddModelError(nameof(booking.Date), "Geçmiş bir gün seçilemez.");
        if (booking.Time < new TimeOnly(8, 0) || booking.Time >= new TimeOnly(20, 0) || booking.Time.Minute % 30 != 0)
            ModelState.AddModelError(nameof(booking.Time), "Saat 08.00–19.30 arasında olmalı.");
        if (!ModelState.IsValid) return View(booking);
        if (await bookings.IsSlotTakenAsync(booking.Date, booking.Time, booking.Id))
        {
            ModelState.AddModelError(nameof(booking.Time), "Bu saat başka bir müşteri tarafından alınmış.");
            return View(booking);
        }
        await bookings.UpdateAsync(booking);
        return RedirectToAction(nameof(Index));
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        await bookings.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cikis()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction(nameof(Giris));
    }
}

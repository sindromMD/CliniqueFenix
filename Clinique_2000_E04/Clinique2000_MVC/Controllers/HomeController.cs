using Clinique2000_MVC.Models;
using Clinique2000_Core.Models;
using Clinique2000_Core.ViewModels;
using Clinique2000_Services.IServices;
using Clinique2000_Utility.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Security.Claims;

namespace Clinique2000_MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        public IClinique2000Services _services { get; set; }
        public HomeController(ILogger<HomeController> logger, IClinique2000Services services)
        {
            _logger = logger;
            _services = services;
        }

        public async Task<IActionResult> Index(string? codePostal)
        {
            Patient? patient = null;
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(userId))
            {
                patient = await _services.patient.GetPatientParUserIdAsync(userId);
            }

            var postalCodeRecherche = string.IsNullOrWhiteSpace(codePostal)
                ? patient?.CodePostal
                : codePostal;
            IReadOnlyList<CliniqueProximiteVM> cliniques = Array.Empty<CliniqueProximiteVM>();
            string? messageRecherche = null;

            if (postalCodeRecherche?.Length > 10)
            {
                messageRecherche = "Code postal introuvable (Québec seulement)";
            }
            else if (!string.IsNullOrWhiteSpace(postalCodeRecherche))
            {
                try
                {
                    postalCodeRecherche = _services.adresse.NormaliserCodePostal(postalCodeRecherche);
                    cliniques = await _services.clinique.ObtenirCliniquesProchesParCodePostalAsync(
                        postalCodeRecherche,
                        max: 3);
                    if (cliniques.Count == 0)
                    {
                        messageRecherche = "Aucune clinique ouverte aujourd'hui près de chez vous.";
                    }
                }
                catch (ValidationException ex)
                {
                    messageRecherche = ex.Message;
                }
            }
            else
            {
                messageRecherche = "Entrez votre code postal";
            }

            ViewData["CodePostalRecherche"] = postalCodeRecherche;
            ViewData["CliniquesProches"] = cliniques;
            ViewData["MessageRecherche"] = messageRecherche;
            return View(patient);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> CliniquesProches(string? codePostal)
        {
            if (string.IsNullOrWhiteSpace(codePostal) || codePostal.Length > 10)
            {
                return BadRequest(new { message = "Code postal introuvable (Québec seulement)" });
            }

            try
            {
                var cliniques = await _services.clinique.ObtenirCliniquesProchesParCodePostalAsync(codePostal, max: 3);
                return PartialView("_CliniquesProchesCards", cliniques);
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> OuvrirListe(int id)
        {
            var urlDetails = Url.Action(
                "DetailsOrdonnes",
                "ListeAttente",
                new { area = "Cliniques", id })!;

            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToPage("/Account/Login", new { area = "Identity", ReturnUrl = Url.Action(nameof(OuvrirListe), new { id }) });
            }

            if (!await _services.patient.UserAuthEstPatientAsync())
            {
                TempData[AppConstants.Info] = "Vous devez être un patient pour consulter une liste d'attente.";
                return RedirectToAction("Create", "Patients", new
                {
                    area = "Patients",
                    returnUrl = urlDetails
                });
            }

            return Redirect(urlDetails);
        }

        [HttpGet("/privacy", Name = "Privacy")]
        [HttpGet("/Home/Privacy")]
        public IActionResult Privacy()
        {
            return View();
        }

        [HttpGet("/about", Name = "About")]
        [HttpGet("/Home/About")]
        public IActionResult About()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public IActionResult Create()
        {
            return View();
        }
    }
}
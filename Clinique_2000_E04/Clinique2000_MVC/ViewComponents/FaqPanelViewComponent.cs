using Clinique2000_Core.Models;
using Clinique2000_Core.ViewModels;
using Clinique2000_Utility.Enum;
using Clinique2000_Services.IServices;
using Clinique2000_Utility.Constants;
using Microsoft.AspNetCore.Mvc;

namespace Clinique2000_MVC.ViewComponents
{
    /// <summary>
    /// Panneau d'aide (FAQ). Remplace l'ancien chatbox codé en dur dans _Layout.cshtml.
    /// Le contenu vient de Data/Faq.json via IFaqService ; les liens sont générés avec Url.Action
    /// à partir d'une clé logique, jamais écrits à la main dans le texte.
    /// </summary>
    public class FaqPanelViewComponent : ViewComponent
    {
        private readonly IFaqService _faq;
        private readonly IClinique2000Services _services;
        private readonly IConfiguration _config;
        private readonly ILogger<FaqPanelViewComponent> _logger;

        public FaqPanelViewComponent(IFaqService faq, IClinique2000Services services,
            IConfiguration config, ILogger<FaqPanelViewComponent> logger)
        {
            _faq = faq;
            _services = services;
            _config = config;
            _logger = logger;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            bool connecte = UserClaimsPrincipal.Identity?.IsAuthenticated == true;

            Patient? patient = null;
            if (connecte)
            {
                try
                {
                    var user = await _services.patient.GetUserAuthAsync();
                    if (user != null)
                        patient = await _services.patient.GetPatientParUserIdAsync(user.Id);
                }
                catch (Exception ex)
                {
                    // L'aide ne doit jamais casser la page.
                    _logger.LogWarning(ex, "FAQ : impossible de charger le patient connecté.");
                }
            }

            bool personnel = connecte && (
                UserClaimsPrincipal.IsInRole(AppConstants.SuperAdminRole) ||
                UserClaimsPrincipal.IsInRole(AppConstants.AdminCliniqueRole) ||
                UserClaimsPrincipal.IsInRole(AppConstants.MedicinRole) ||
                UserClaimsPrincipal.IsInRole(AppConstants.ReceptionnisteRole));

            var profil = personnel ? FaqProfil.Personnel
                       : patient != null ? FaqProfil.Patient
                       : FaqProfil.Visiteur;

            var entries = _faq.ObtenirPourProfil(profil);

            var items = entries.Select(e => new FaqItemVM
            {
                Id = e.Id,
                Categorie = e.Categorie,
                Question = e.Question,
                Etapes = e.Etapes,
                Note = e.Note,
                NoteVisiteur = profil == FaqProfil.Visiteur ? e.NoteVisiteur : null,
                ActionUrl = ResoudreUrl(e.ActionKey, connecte, patient),
                ActionLabel = e.ActionLabel,
                Recherche = e.TexteRecherche()
            }).ToList();

            // Une action sans URL (clé inconnue) disparaît plutôt que de produire un lien cassé.
            foreach (var item in items.Where(i => i.ActionUrl == null && i.ActionLabel != null))
            {
                _logger.LogWarning("FAQ : action sans URL pour « {FaqId} ».", item.Id);
                item.ActionLabel = null;
            }

            foreach (var item in items)
            {
                item.Liees = items.Where(o => o.Categorie == item.Categorie && o.Id != item.Id).Take(2).ToList();
            }

            var usedCats = items.Select(i => i.Categorie).ToHashSet();
            var vm = new FaqPanelVM
            {
                Profil = profil,
                ContactEmail = _config["Faq:ContactEmail"] ?? "office@clinique.ca",
                FeedbackUrl = Url.Action("Feedback", "Faq", new { area = "" }) ?? "/Faq/Feedback",
                Categories = _faq.Categories.Where(c => usedCats.Contains(c.Id)).ToList(),
                Items = items
            };
            return View(vm);
        }

        /// <summary>Clé logique → URL. Un seul endroit à modifier si une page change de route.</summary>
        private string? ResoudreUrl(string? key, bool connecte, Patient? patient)
        {
            switch (key)
            {
                case null:
                case "":
                    return null;
                case "creer-dossier":
                    return connecte
                        ? Url.Action("Create", "Patients", new { area = "Patients" })
                        : Url.Page("/Account/Login", new { area = "Identity" });
                case "mon-profil":
                    return patient != null
                        ? Url.Action("Details", "Patients", new { area = "Patients", id = patient.PatientId })
                        : ResoudreUrl("creer-dossier", connecte, patient);
                case "cliniques-proximite":
                    // Patient : page complète. Sinon : le bloc de recherche de la page d'accueil (#proximite).
                    return patient != null
                        ? Url.Action("IndexCliniquesAProximite", "Cliniques", new { area = "Cliniques" })
                        : Url.Action("Index", "Home", new { area = "" }, null, null, "proximite");
                case "accueil":
                    return Url.Action("Index", "Home", new { area = "" });
                default:
                    return null;
            }
        }
    }
}

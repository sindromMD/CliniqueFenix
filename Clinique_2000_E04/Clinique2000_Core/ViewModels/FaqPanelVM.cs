using Clinique2000_Core.DTO;
using Clinique2000_Utility.Enum;
using Clinique2000_Core.Models;

namespace Clinique2000_Core.ViewModels
{
    public class FaqPanelVM
    {
        public FaqProfil Profil { get; set; }
        public string ContactEmail { get; set; } = "office@clinique.ca";
        public string FeedbackUrl { get; set; } = "";
        public List<FaqCategorie> Categories { get; set; } = new();
        public List<FaqItemVM> Items { get; set; } = new();
    }

    public class FaqItemVM
    {
        public string Id { get; set; } = "";
        public string Categorie { get; set; } = "";
        public string Question { get; set; } = "";
        public List<string> Etapes { get; set; } = new();
        public string? Note { get; set; }

        /// <summary>Renseignée seulement pour un visiteur non connecté.</summary>
        public string? NoteVisiteur { get; set; }
        public string? ActionUrl { get; set; }
        public string? ActionLabel { get; set; }

        /// <summary>Texte normalisé (sans accents, minuscules) pour la recherche côté navigateur.</summary>
        public string Recherche { get; set; } = "";
        public List<FaqItemVM> Liees { get; set; } = new();
    }
}

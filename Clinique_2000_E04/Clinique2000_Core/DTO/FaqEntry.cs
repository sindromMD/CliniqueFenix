using Clinique2000_Utility;
using Clinique2000_Utility.Enum;

namespace Clinique2000_Core.DTO
{
    public class FaqEntry
    {
        /// <summary>Identifiant stable (slug), utilisé dans le DOM et pour le feedback.</summary>
        public string Id { get; set; } = "";
        public string Categorie { get; set; } = "";
        public string Question { get; set; } = "";
        public List<string> Etapes { get; set; } = new();
        public string? Note { get; set; }

        /// <summary>Note supplémentaire affichée seulement aux visiteurs non connectés.</summary>
        public string? NoteVisiteur { get; set; }

        /// <summary>Clé logique de la page cible (ex. "cliniques-proximite"). Le MVC la transforme en URL.</summary>
        public string? ActionKey { get; set; }
        public string? ActionLabel { get; set; }

        public List<FaqProfil> Profils { get; set; } = new() { FaqProfil.Visiteur, FaqProfil.Patient, FaqProfil.Personnel };

        /// <summary>Permet de préparer une réponse avant que la fonctionnalité soit livrée.</summary>
        public bool Actif { get; set; } = true;

        public string TexteRecherche()
        {
            var parts = new List<string> { Question };
            parts.AddRange(Etapes);
            if (!string.IsNullOrWhiteSpace(Note)) parts.Add(Note!);
            return FaqTexte.Normaliser(string.Join(' ', parts));
        }
    }
}

using Clinique2000_Core.DTO;
using Clinique2000_Utility.Enum;
using Clinique2000_Services.IServices;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Clinique2000_Services.Services
{
    /// <summary>
    /// Source unique de la FAQ : un fichier JSON chargé une fois au démarrage (singleton).
    /// Les erreurs de contenu (doublons, catégorie inconnue…) font échouer le démarrage, pas l'utilisateur.
    /// </summary>
    public sealed class FaqService : IFaqService
    {
        private static readonly JsonSerializerOptions Options = new()
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true,
            Converters = { new JsonStringEnumConverter() }
        };

        private readonly FaqCatalogue _catalogue;

        public FaqService(FaqCatalogue catalogue)
        {
            Valider(catalogue);
            _catalogue = catalogue;
        }

        public static FaqService FromJson(string json)
        {
            var catalogue = JsonSerializer.Deserialize<FaqCatalogue>(json, Options)
                            ?? throw new InvalidDataException("Le fichier de FAQ est vide.");
            return new FaqService(catalogue);
        }

        public static FaqService FromFile(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException("Fichier de FAQ introuvable.", path);
            return FromJson(File.ReadAllText(path));
        }

        public IReadOnlyList<FaqCategorie> Categories => _catalogue.Categories;

        public IReadOnlyList<FaqEntry> ObtenirPourProfil(FaqProfil profil) =>
            _catalogue.Entries.Where(e => e.Actif && e.Profils.Contains(profil)).ToList();

        public FaqEntry? Trouver(string id) =>
            _catalogue.Entries.FirstOrDefault(e => e.Actif && e.Id == id);

        private static void Valider(FaqCatalogue c)
        {
            var categories = new HashSet<string>();
            foreach (var cat in c.Categories)
            {
                if (string.IsNullOrWhiteSpace(cat.Id) || string.IsNullOrWhiteSpace(cat.Libelle))
                    throw new InvalidDataException("FAQ : une catégorie n'a pas d'id ou de libellé.");
                if (!categories.Add(cat.Id))
                    throw new InvalidDataException($"FAQ : catégorie en double « {cat.Id} ».");
            }

            var ids = new HashSet<string>();
            foreach (var e in c.Entries)
            {
                if (string.IsNullOrWhiteSpace(e.Id))
                    throw new InvalidDataException("FAQ : une entrée n'a pas d'id.");
                if (!ids.Add(e.Id))
                    throw new InvalidDataException($"FAQ : id en double « {e.Id} ».");
                if (!categories.Contains(e.Categorie))
                    throw new InvalidDataException($"FAQ : catégorie inconnue « {e.Categorie} » pour « {e.Id} ».");
                if (string.IsNullOrWhiteSpace(e.Question) || e.Etapes.Count == 0 || e.Etapes.Any(string.IsNullOrWhiteSpace))
                    throw new InvalidDataException($"FAQ : question ou étapes manquantes pour « {e.Id} ».");
                if (e.Profils.Count == 0)
                    throw new InvalidDataException($"FAQ : aucun profil pour « {e.Id} ».");
                if (string.IsNullOrWhiteSpace(e.ActionKey) != string.IsNullOrWhiteSpace(e.ActionLabel))
                    throw new InvalidDataException($"FAQ : ActionKey et ActionLabel vont ensemble pour « {e.Id} ».");
            }
        }
    }
}

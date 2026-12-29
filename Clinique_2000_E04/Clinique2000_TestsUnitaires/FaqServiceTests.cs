using Clinique2000_Core.DTO;
using Clinique2000_Utility;
using Clinique2000_Utility.Enum;
using Clinique2000_Services.Services;
using System;
using System.IO;
using System.Linq;
using Xunit;

namespace Clinique2000_TestsUnitaires
{
    public class FaqServiceTests
    {
        private const string JsonValide = @"{
  ""categories"": [ { ""id"": ""rdv"", ""libelle"": ""Rendez-vous"" } ],
  ""entries"": [
    { ""id"": ""a"", ""categorie"": ""rdv"", ""question"": ""Q A ?"", ""etapes"": [ ""e1"" ] },
    { ""id"": ""b"", ""categorie"": ""rdv"", ""question"": ""Q B ?"", ""etapes"": [ ""e1"" ], ""profils"": [ ""Patient"" ] },
    { ""id"": ""c"", ""categorie"": ""rdv"", ""question"": ""Q C ?"", ""etapes"": [ ""e1"" ], ""actif"": false }
  ]
}";

        [Fact]
        public void ObtenirPourProfil_Visiteur_NeVoitQueLesEntreesPourTous()
        {
            var svc = FaqService.FromJson(JsonValide);
            var ids = svc.ObtenirPourProfil(FaqProfil.Visiteur).Select(e => e.Id).ToList();
            Assert.Equal(new[] { "a" }, ids);
        }

        [Fact]
        public void ObtenirPourProfil_Patient_VoitAussiLesEntreesReservees()
        {
            var svc = FaqService.FromJson(JsonValide);
            var ids = svc.ObtenirPourProfil(FaqProfil.Patient).Select(e => e.Id).ToList();
            Assert.Equal(new[] { "a", "b" }, ids);
        }

        [Fact]
        public void EntreeInactive_NEstNiListeeNiTrouvee()
        {
            var svc = FaqService.FromJson(JsonValide);
            Assert.Null(svc.Trouver("c"));
            Assert.DoesNotContain(svc.ObtenirPourProfil(FaqProfil.Patient), e => e.Id == "c");
        }

        [Fact]
        public void Trouver_IdInconnu_RetourneNull()
        {
            var svc = FaqService.FromJson(JsonValide);
            Assert.Null(svc.Trouver("nope"));
        }

        [Fact]
        public void IdEnDouble_LeveUneException()
        {
            var json = JsonValide.Replace(@"""id"": ""b""", @"""id"": ""a""");
            Assert.Throws<InvalidDataException>(() => FaqService.FromJson(json));
        }

        [Fact]
        public void CategorieInconnue_LeveUneException()
        {
            var json = JsonValide.Replace(@"""categorie"": ""rdv"", ""question"": ""Q A", @"""categorie"": ""zzz"", ""question"": ""Q A");
            Assert.Throws<InvalidDataException>(() => FaqService.FromJson(json));
        }

        [Fact]
        public void ActionKeySansLabel_LeveUneException()
        {
            var json = JsonValide.Replace(@"""etapes"": [ ""e1"" ] },
    { ""id"": ""b""", @"""etapes"": [ ""e1"" ], ""actionKey"": ""mon-profil"" },
    { ""id"": ""b""");
            Assert.Throws<InvalidDataException>(() => FaqService.FromJson(json));
        }

        [Theory]
        [InlineData("Où vérifier l’état ?", "ou verifier l'etat ?")]
        [InlineData("  CODE Postal  ", "code postal")]
        [InlineData(null, "")]
        public void Normaliser_RetireAccentsEtMajuscules(string? entree, string attendu)
        {
            Assert.Equal(attendu, FaqTexte.Normaliser(entree));
        }

        [Fact]
        public void TexteRecherche_TrouveUnMotSansAccentDansLesEtapes()
        {
            var entry = new FaqEntry { Id = "x", Question = "Annuler", Etapes = { "Ouvrez « Patient », puis « Mon profil »." } };
            Assert.Contains("mon profil", entry.TexteRecherche());
        }

        [Fact]
        public void FaqJsonReelDuProjet_EstValide()
        {
            // Garde-fou : une faute dans App_Data/Faq.json casse ce test, pas la production.
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            string? chemin = null;
            while (dir != null && chemin == null)
            {
                var candidat = Path.Combine(dir.FullName, "Clinique2000_MVC", "App_Data", "Faq.json");
                if (File.Exists(candidat)) chemin = candidat;
                dir = dir.Parent;
            }
            Assert.True(chemin != null, "App_Data/Faq.json est introuvable depuis le dossier des tests.");

            var svc = FaqService.FromFile(chemin!);
            Assert.NotEmpty(svc.ObtenirPourProfil(FaqProfil.Visiteur));
            Assert.NotEmpty(svc.ObtenirPourProfil(FaqProfil.Patient));
        }
    }
}

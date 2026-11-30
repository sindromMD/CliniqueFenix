using Clinique2000_Core.Models;
using Clinique2000_Core.ViewModels;
using Clinique2000_DataAccess.Data;
using Clinique2000_Services.Services;
using Clinique2000_Utility;
using Clinique2000_Utility.Enum;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Xunit;

namespace Clinique2000_TestsUnitaires
{
    public class CliniqueProximiteServiceTests
    {
        [Theory]
        [InlineData("j4h3m6", "J4H 3M6")]
        [InlineData("J4H 3M6", "J4H 3M6")]
        [InlineData(" j4h  3m6 ", "J4H 3M6")]
        public void NormaliserCodePostal_AccepteLesFormatsEquivalents(string entree, string attendu)
        {
            using var context = CreateContext();
            var service = new AdresseService(context);

            Assert.Equal(attendu, service.NormaliserCodePostal(entree));
        }

        [Theory]
        [InlineData("Invalid")]
        [InlineData("D4H 3M6")]
        public void NormaliserCodePostal_RefuseUnFormatInvalide(string entree)
        {
            using var context = CreateContext();
            var service = new AdresseService(context);

            Assert.Throws<ValidationException>(() => service.NormaliserCodePostal(entree));
        }

        [Fact]
        public async Task ObtenirCliniquesProchesParCodePostalAsync_TrieParDisponibilitePuisDistanceEtLimiteLesResultats()
        {
            await using var context = CreateContext();
            var postalPatient = AddLocation(context, "J4H 3M6", 45.0, -73.0);
            AddClinic(context, 1, "Places éloignées", "J4H 3M7", 45.10, -73.0, 8, 17, isOpen: true, freeSlots: 1);
            AddClinic(context, 2, "Places proches", "J4H 3M8", 45.01, -73.0, 8, 17, isOpen: true, freeSlots: 1);
            AddClinic(context, 3, "Complète", "J4H 3M9", 45.001, -73.0, 8, 17, isOpen: false, freeSlots: 0);
            AddClinic(context, 4, "Ouvre bientôt", "J4H 3N1", 45.002, -73.0, 12, 17, isOpen: false, freeSlots: 0);
            AddClinic(context, 5, "Réservations désactivées", "J4H 3N2", 45.0, -73.0, 8, 17, isOpen: true, freeSlots: 1, reservationsActivees: false);
            AddClinic(context, 6, "Déjà fermée", "J4H 3N3", 45.0, -73.0, 8, 9, isOpen: true, freeSlots: 1);
            await context.SaveChangesAsync();

            var service = new CliniqueService(
                context,
                new AdresseService(context),
                MockConsultationService(),
                new FixedClock(new DateTime(2026, 7, 14, 14, 0, 0, DateTimeKind.Utc)));

            var result = await service.ObtenirCliniquesProchesParCodePostalAsync(postalPatient.PostalCode, max: 3);

            Assert.Equal(3, result.Count);
            Assert.Equal(EtatCliniqueProximite.PlacesDisponibles, result[0].Etat);
            Assert.Equal("Places proches", result[0].Nom);
            Assert.Equal(EtatCliniqueProximite.PlacesDisponibles, result[1].Etat);
            Assert.Equal("Places éloignées", result[1].Nom);
            Assert.Equal(EtatCliniqueProximite.Complete, result[2].Etat);
        }

        [Fact]
        public async Task ObtenirCliniquesProchesParCodePostalAsync_ClasseUneOuvertureFutureApresLesListesCompletes()
        {
            await using var context = CreateContext();
            AddLocation(context, "J4H 3M6", 45.0, -73.0);
            AddClinic(context, 1, "Ouvre bientôt", "J4H 3M7", 45.001, -73.0, 12, 17, isOpen: false, freeSlots: 0);
            AddClinic(context, 2, "Complète", "J4H 3M8", 45.002, -73.0, 8, 17, isOpen: false, freeSlots: 0);
            await context.SaveChangesAsync();

            var service = new CliniqueService(
                context,
                new AdresseService(context),
                MockConsultationService(),
                new FixedClock(new DateTime(2026, 7, 14, 14, 0, 0, DateTimeKind.Utc)));

            var result = await service.ObtenirCliniquesProchesParCodePostalAsync(" j4h  3m6 ", max: 5);

            Assert.Equal(new[] { EtatCliniqueProximite.Complete, EtatCliniqueProximite.OuvreBientot },
                result.Select(clinique => clinique.Etat));
        }

        [Fact]
        public async Task ObtenirCliniquesProchesParCodePostalAsync_UtiliseLaDateLocaleDeLaClinique()
        {
            await using var context = CreateContext();
            AddLocation(context, "J4H 3M6", 45.0, -73.0);
            AddClinic(
                context,
                1,
                "Clinique près de minuit",
                "J4H 3M7",
                45.001,
                -73.0,
                8,
                23.99,
                isOpen: false,
                freeSlots: 0,
                effectiveDate: new DateTime(2026, 11, 14));
            await context.SaveChangesAsync();

            var service = new CliniqueService(
                context,
                new AdresseService(context),
                MockConsultationService(),
                new FixedClock(new DateTime(2026, 11, 15, 4, 30, 0, DateTimeKind.Utc)));

            var result = await service.ObtenirCliniquesProchesParCodePostalAsync("J4H 3M6", max: 5);

            var clinic = Assert.Single(result);
            Assert.Equal(EtatCliniqueProximite.Complete, clinic.Etat);
        }

        [Fact]
        public async Task ObtenirCliniquesProchesParCodePostalAsync_RefuseUnCodePostalInconnuDuQuebec()
        {
            await using var context = CreateContext();
            var service = new CliniqueService(
                context,
                new AdresseService(context),
                MockConsultationService(),
                new FixedClock(new DateTime(2026, 7, 14, 14, 0, 0, DateTimeKind.Utc)));

            var exception = await Assert.ThrowsAsync<ValidationException>(() =>
                service.ObtenirCliniquesProchesParCodePostalAsync("J4H 3M6", max: 3));

            Assert.Equal("Code postal introuvable (Québec seulement)", exception.Message);
        }

        private static CliniqueDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<CliniqueDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new CliniqueDbContext(options);
        }

        private static AdressesQuebec AddLocation(
            CliniqueDbContext context,
            string postalCode,
            double latitude,
            double longitude)
        {
            var location = new AdressesQuebec
            {
                PostalCode = postalCode,
                City = "Longueuil",
                ProvinceAbbr = "QC",
                TimeZone = 5,
                Latitude = latitude,
                Longitude = longitude
            };
            context.AdressesQuebec.Add(location);
            return location;
        }

        private static void AddClinic(
            CliniqueDbContext context,
            int id,
            string name,
            string postalCode,
            double latitude,
            double longitude,
            double openingHour,
            double closingHour,
            bool isOpen,
            int freeSlots,
            bool reservationsActivees = true,
            DateTime? effectiveDate = null)
        {
            var adresse = new Adresse
            {
                AdresseID = id,
                Numero = "1",
                Rue = "Rue de la Clinique",
                Ville = "Longueuil",
                Province = "Québec",
                Pays = "Canada",
                CodePostal = postalCode
            };
            AddLocation(context, postalCode, latitude, longitude);
            var clinic = new Clinique
            {
                CliniqueID = id,
                NomClinique = name,
                Courriel = $"clinique{id}@example.com",
                HeureOuverture = TimeSpan.FromHours(openingHour),
                HeureFermeture = TimeSpan.FromHours(closingHour),
                TempsMoyenConsultation = 30,
                EstActive = true,
                AdresseID = id,
                Adresse = adresse,
                CreateurID = $"creator-{id}",
                Statut = StatutApprobationEnum.Approuve
            };
            var list = new ListeAttente
            {
                ListeAttenteID = id,
                CliniqueID = id,
                Clinique = clinic,
                DateEffectivite = effectiveDate ?? new DateTime(2026, 7, 14),
                ReservationsActivees = reservationsActivees,
                IsOuverte = isOpen,
                HeureOuverture = TimeSpan.FromHours(openingHour),
                HeureFermeture = TimeSpan.FromHours(closingHour),
                NbMedecinsDispo = Math.Max(1, freeSlots)
            };
            clinic.ListeAttente = new List<ListeAttente> { list };
            context.Cliniques.Add(clinic);
            context.Adresses.Add(adresse);
            context.ListeAttentes.Add(list);

            if (freeSlots > 0)
            {
                var plage = new PlageHoraire
                {
                    PlageHoraireID = id,
                    ListeAttenteID = id,
                    ListeAttente = list,
                    HeureDebut = new DateTime(2026, 7, 14, (int)openingHour, 0, 0),
                    HeureFin = new DateTime(2026, 7, 14, (int)openingHour, 30, 0),
                    Consultations = new List<Consultation>()
                };
                for (var index = 0; index < freeSlots; index++)
                {
                    plage.Consultations.Add(new Consultation
                    {
                        ConsultationID = id * 10 + index,
                        PlageHoraireID = id,
                        PlageHoraire = plage,
                        HeureDateDebutPrevue = plage.HeureDebut,
                        HeureDateFinPrevue = plage.HeureFin,
                        StatutConsultation = StatutConsultation.DisponiblePourReservation
                    });
                }

                context.PlagesHoraires.Add(plage);
            }
        }

        private static Clinique2000_Services.IServices.IConsultationService MockConsultationService()
        {
            return Moq.Mock.Of<Clinique2000_Services.IServices.IConsultationService>();
        }

        private sealed class FixedClock : IClock
        {
            public FixedClock(DateTime utcNow)
            {
                UtcNow = utcNow;
            }

            public DateTime UtcNow { get; }
        }
    }
}

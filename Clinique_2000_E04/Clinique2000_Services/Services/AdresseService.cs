using Clinique2000_Core.Models;
using Clinique2000_DataAccess.Data;
using Clinique2000_Services.IServices;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Clinique2000_Services.Services
{
    public class AdresseService : ServiceBaseAsync<Adresse>, IAdresseService
    {
        private readonly CliniqueDbContext _context;

        public AdresseService(CliniqueDbContext dbContext) : base(dbContext)
        {
            _context = dbContext;
        }

        public async Task<bool> VerifierCodePostalValideAsync(string codePostal)
        {
            string codePostalNormalise;
            try
            {
                codePostalNormalise = NormaliserCodePostal(codePostal);
            }
            catch (ValidationException)
            {
                throw new ValidationException("Le format du code postal n'est pas valide (Ex: A1A 1A1).");
            }

            var codePostalExist = await _context.AdressesQuebec.AnyAsync(a => a.PostalCode == codePostalNormalise);
            if(!codePostalExist)
            {
                throw new ValidationException("Le code postal n'existe pas, saisir un vrai code postal");
            }

            return codePostalExist;
        }


        public async Task<double> CalculerDistanceEntre2CodesPostaux(string postalCode1, string postalCode2)
        {
            AdressesQuebec? location1;
            AdressesQuebec? location2;
            try
            {
                location1 = await GetLocationByPostalCodeAsync(postalCode1);
                location2 = await GetLocationByPostalCodeAsync(postalCode2);
            }
            catch (ValidationException ex)
            {
                throw new ArgumentException("One or both postal codes are invalid.", ex);
            }

            if (location1 == null || location2 == null)
            {
                throw new ArgumentException("One or both postal codes are invalid.");
            }

            return CalculerDistance(location1.Latitude, location1.Longitude, location2.Latitude, location2.Longitude);
        }

        public async Task<AdressesQuebec?> GetLocationByPostalCodeAsync(string postalCode)
        {
            var codePostalNormalise = NormaliserCodePostal(postalCode);
            return await _context.AdressesQuebec.FirstOrDefaultAsync(a => a.PostalCode == codePostalNormalise);
        }

        public string NormaliserCodePostal(string postalCode)
        {
            var codeNormalise = new string((postalCode ?? string.Empty)
                .Where(character => !char.IsWhiteSpace(character))
                .ToArray())
                .ToUpperInvariant();

            if (!Regex.IsMatch(codeNormalise, @"^[ABCEGHJ-NPRSTVXY]\d[ABCEGHJ-NPRSTV-Z]\d[ABCEGHJ-NPRSTV-Z]\d$"))
            {
                throw new ValidationException("Code postal introuvable (Québec seulement)");
            }

            return $"{codeNormalise[..3]} {codeNormalise[3..]}";
        }

        public double CalculerDistance(double lat1, double lon1, double lat2, double lon2)
        {
            double R = 6371; // Radius of the Earth in kilometers
            double dLat = ToRadians(lat2 - lat1);
            double dLon = ToRadians(lon2 - lon1);
            lat1 = ToRadians(lat1);
            lat2 = ToRadians(lat2);

            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(lat1) * Math.Cos(lat2) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return Math.Round((R * c),2); // Distance in KM
        }

        public double ToRadians(double angle)
        {
            return Math.PI * angle / 180.0;
        }
    }
}

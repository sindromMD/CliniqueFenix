namespace Clinique2000_Core.ViewModels
{
    public enum EtatCliniqueProximite
    {
        PlacesDisponibles,
        Complete,
        OuvreBientot
    }

    public class CliniqueProximiteVM
    {
        public int CliniqueID { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Ville { get; set; } = string.Empty;
        public string AdresseComplete { get; set; } = string.Empty;
        public double DistanceKm { get; set; }
        public EtatCliniqueProximite Etat { get; set; }
        public int PlacesLibres { get; set; }
        public TimeSpan HeureOuverture { get; set; }
        public TimeSpan HeureFermeture { get; set; }
        public DateTime DateEffectivite { get; set; }
        public int ListeAttenteID { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double LatitudePatient { get; set; }
        public double LongitudePatient { get; set; }
    }
}

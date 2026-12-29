namespace Clinique2000_Core.DTO
{
    /// <summary>Contenu complet de App_Data/Faq.json.</summary>
    public class FaqCatalogue
    {
        public List<FaqCategorie> Categories { get; set; } = new();
        public List<FaqEntry> Entries { get; set; } = new();
    }
}

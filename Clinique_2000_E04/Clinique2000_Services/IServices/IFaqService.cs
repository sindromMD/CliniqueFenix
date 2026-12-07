using Clinique2000_Core.DTO;
using Clinique2000_Utility.Enum;

namespace Clinique2000_Services.IServices
{
    public interface IFaqService
    {
        IReadOnlyList<FaqCategorie> Categories { get; }

        /// <summary>Entrées actives visibles pour ce profil, dans l'ordre du fichier.</summary>
        IReadOnlyList<FaqEntry> ObtenirPourProfil(FaqProfil profil);

        FaqEntry? Trouver(string id);
    }
}

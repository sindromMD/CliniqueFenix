using System.Globalization;
using System.Text;

namespace Clinique2000_Utility
{
    public static class FaqTexte
    {
        /// <summary>Minuscules, sans accents, apostrophes typographiques normalisées. Utilisé pour la recherche.</summary>
        public static string Normaliser(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";
            var decomposed = s.Trim().ToLowerInvariant().Replace('’', '\'').Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(decomposed.Length);
            foreach (var ch in decomposed)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                    sb.Append(ch);
            }
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }
    }
}

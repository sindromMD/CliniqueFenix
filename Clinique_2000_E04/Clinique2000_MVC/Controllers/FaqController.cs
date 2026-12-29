using Clinique2000_Services.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Clinique2000_MVC.Controllers
{
    /// <summary>Reçoit le « Cette réponse vous a-t-elle aidé ? ». Pour l'instant : journalisation seulement.</summary>
    [AllowAnonymous]
    public class FaqController : Controller
    {
        private readonly IFaqService _faq;
        private readonly ILogger<FaqController> _logger;

        public FaqController(IFaqService faq, ILogger<FaqController> logger)
        {
            _faq = faq;
            _logger = logger;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Feedback([FromForm] string id, [FromForm] bool utile)
        {
            // Id inconnu ou désactivé : on ne journalise pas n'importe quoi.
            if (string.IsNullOrWhiteSpace(id) || id.Length > 64 || _faq.Trouver(id) == null)
                return BadRequest();

            _logger.LogInformation("FAQ feedback : {FaqId} utile={Utile}", id, utile);
            return NoContent();
        }
    }
}

using Clinique2000_Core.ViewModels;
using Clinique2000_MVC.Controllers;
using Clinique2000_Services.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Clinique2000_TestsUnitaires
{
    public class HomeControllerNearbyTests
    {
        [Fact]
        public async Task CliniquesProches_RetourneLaVuePartielleAvecTroisResultatsMaximum()
        {
            var cliniques = new List<CliniqueProximiteVM>
            {
                new() { CliniqueID = 1, Nom = "Clinique A" }
            };
            var services = new Mock<IClinique2000Services>();
            services.Setup(service =>
                    service.clinique.ObtenirCliniquesProchesParCodePostalAsync("j4h3m6", 3))
                .ReturnsAsync(cliniques);
            var controller = CreateController(services.Object);

            var result = await controller.CliniquesProches("j4h3m6");

            var partial = Assert.IsType<PartialViewResult>(result);
            Assert.Equal("_CliniquesProchesCards", partial.ViewName);
            Assert.Same(cliniques, partial.Model);
        }

        [Fact]
        public async Task CliniquesProches_RefuseUnCodePostalTropLongSansAppelerLeService()
        {
            var services = new Mock<IClinique2000Services>();
            var controller = CreateController(services.Object);

            var result = await controller.CliniquesProches("J4H 3M6 et plus");

            Assert.IsType<BadRequestObjectResult>(result);
            services.Verify(service =>
                service.clinique.ObtenirCliniquesProchesParCodePostalAsync(
                    It.IsAny<string>(),
                    It.IsAny<int>()), Times.Never);
        }

        private static HomeController CreateController(IClinique2000Services services)
        {
            return new HomeController(Mock.Of<ILogger<HomeController>>(), services)
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext()
                }
            };
        }
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using veeb_TARpv23.Models;

namespace veeb_TARpv23.Controllers
{
    [Route("api/[controller]")] 
    [ApiController] 
    public class ToodeController : ControllerBase
    {
        private static Toode _toode = new Toode(1, "Koola", 1.5, true);

        [HttpGet]
        public Toode GetToode()
        {
            return _toode;
        }

        [HttpGet("suurenda-hinda")]
        public Toode SuurendaHinda()
        {
            _toode.Price = _toode.Price + 1;
            return _toode;
        }

        // Ülesanne 1
        [HttpGet("aktiivsust")]
        public Toode Aktiivsus()
        {
            _toode.IsActive = !_toode.IsActive;
            return _toode;
        }

        // Ülesanne 2
        [HttpGet("nime-muutmine/{uusNimi}")]
        public Toode NimeMuutmine(string uusNimi)
        {
            _toode.Name = uusNimi;
            return _toode;
        }

        // Ülesanne 3
        [HttpGet("muuda-hinda/{jarjekorranumber}")]
        public Toode MuudaHind(int jarjekorranumber)
        {
            if (jarjekorranumber <= 0)
            {
                throw new ArgumentException("Järjekorra number peab ületama nulli");
            }
            _toode.Price *= jarjekorranumber;
            return _toode;
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using veeb_TARpv23.Models;

namespace veeb_TARpv23.Controllers
{
    [Route("api/[controller]")] 
    [ApiController] 
    public class TootedController : ControllerBase
    {
        private static List<Toode> _tooted = new List<Toode>{
        new Toode(1,"Koola", 1.5, true),
        new Toode(2,"Fanta", 1.0, false),
        new Toode(3,"Sprite", 1.7, true),
        new Toode(4,"Vichy", 2.0, true),
        new Toode(5,"Vitamin well", 2.5, true)
        };


        // https://localhost:7052/tooted
        [HttpGet]
        public List<Toode> Get()
        {
            return _tooted;
        }

        [HttpGet("kustuta/{index}")]
        public List<Toode> Delete(int index)
        {
            _tooted.RemoveAt(index); 
            return _tooted; 
        }

        [HttpGet("kustuta2/{index}")]
        public string Delete2(int index)
        {
            _tooted.RemoveAt(index);
            return "Kustutatud!";
        }

        [HttpGet("lisa/{id}/{nimi}/{hind}/{aktiivne}")]
        public List<Toode> Add(int id, string nimi, double hind, bool aktiivne)
        {
            Toode toode = new Toode(id, nimi, hind, aktiivne);  
            _tooted.Add(toode); 
            return _tooted;
        }

        [HttpGet("lisa")] 
        public List<Toode> Add2([FromQuery] int id, [FromQuery] string nimi, [FromQuery] double hind, [FromQuery] bool aktiivne)
        {
            Toode toode = new Toode(id, nimi, hind, aktiivne);  
            _tooted.Add(toode); 
            return _tooted;
        }

        [HttpGet("hind-dollaritesse/{kurss}")] 
        public List<Toode> Dollaritesse(double kurss)
        {
            for (int i = 0; i < _tooted.Count; i++) 
            {
                _tooted[i].Price = _tooted[i].Price * kurss; 
            }
            return _tooted; 
        }

        [HttpGet("hind-dollaritesse2/{kurss}")] 
        public List<Toode> Dollaritesse2(double kurss)
        {
            foreach (var t in _tooted) 
            {
                t.Price = t.Price * kurss;
            }

            return _tooted;
        }

        // Ülesanne 1
        [HttpGet("kustuta-koik")]
        public string KustutaKoik()
        {
            _tooted.Clear();
            return "Kõik tooted on kustutatud";
        }

        // Ülesanne 2
        [HttpGet("aktiivsuse-muutuma")]
        public List<Toode> MuutusAktiivne()
        {
            foreach (var t in _tooted)
            {
                t.IsActive = false;
            }
            return _tooted;
        }

        // Ülesanne 3
        [HttpGet("uks/{index}")]
        public ActionResult<Toode> GetByIndex(int index)
        {
            if (index < 0 || index >= _tooted.Count)
            {
                return NotFound("Toodet ei ole sellise indeksiga  ");
            }
            return _tooted[index];
        }

        // Ülesanne 4
        [HttpGet("korge-hind")]
        public ActionResult<Toode> GetKoigesuurem()
        {
            if (_tooted.Count == 0)
            {
                return NotFound("Ei ole toodet ");
            }
            var korgehind = _tooted.OrderByDescending(t => t.Price).FirstOrDefault();
            return korgehind!;
        }
    }
}
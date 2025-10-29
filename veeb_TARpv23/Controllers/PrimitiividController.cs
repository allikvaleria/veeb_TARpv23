using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace veeb_TARpv23.Controllers
{
    [Route("api/[controller]")] 
    [ApiController] 
    public class PrimitiividController : ControllerBase
    {
        [HttpGet("hello-world")]
        public string HelloWorld()
        {
            return "Hello world at " + DateTime.Now;
        }

        [HttpGet("hello-variable/{nimi}")]
        public string HelloVariable(string nimi)
        {
            return "Hello " + nimi;
        }

        [HttpGet("add/{nr1}/{nr2}")]
        public int AddNumbers(int nr1, int nr2)
        {
            return nr1 + nr2;
        }

        [HttpGet("multiply/{nr1}/{nr2}")]
        public int Multiply(int nr1, int nr2)
        {
            return nr1 * nr2;
        }

        [HttpGet("do-logs/{arv}")]
        public void DoLogs(int arv)
        {
            for (int i = 0; i < arv; i++)
            {
                Console.WriteLine("See on logi nr " + i);
            }
        }

        // Ülesanne 1
        [HttpGet("random-number/{nr1}/{nr2}")]
        public int RandomNumber(int nr1, int nr2)
        {
            if (nr1 > nr2)
            {
                int temp = nr1;
                nr1 = nr2;
                nr2 = temp;
            }
            Random random = new Random();
            return random.Next(nr1, nr2);
        }

        // Ülesanne 2
        [HttpGet("age/{birthdayYears}")]
        public string GetAge(int birthdayYears)
        {
            DateTime currentdate = DateTime.Now;
            int age = currentdate.Year - birthdayYears;
            DateTime birthdayThisYear = new DateTime(currentdate.Year, 1, 1);
            if (currentdate < birthdayThisYear)
            {
                age--;
            }
            return $"Oled {age} aastat vana";
        }
    }
}
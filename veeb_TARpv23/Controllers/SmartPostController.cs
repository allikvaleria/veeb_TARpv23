using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Linq;
using System.Collections.Generic;

namespace veeb_TARpv23.Controllers
{
    [Route("[controller]")]
    [ApiController] 
    public class SmartPostController : ControllerBase
    {
        private readonly HttpClient _httpClient;

        public SmartPostController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        [HttpGet]
        public async Task<IActionResult> GetSmartPost()
        {
            var request = new HttpRequestMessage(HttpMethod.Get, "https://my.smartpost.ee/api/ext/v1/places?country=EE");
            request.Headers.Add("User-Agent", "SmartPostClient/1.0");
            var response = await _httpClient.SendAsync(request);
            var xmlString = await response.Content.ReadAsStringAsync();
            var xdoc = XDocument.Parse(xmlString);
            var places = xdoc.Descendants("item").Select(x => new SmartPostPlace
            {
                PlaceId = (string?)x.Element("place_id"),
                Name = (string?)x.Element("name"),
                Address = (string?)x.Element("address"),
                City = (string?)x.Element("city"),
                PostalCode = (string?)x.Element("postalcode"),
                Type = (string?)x.Element("type"),
                Lat = (double?)x.Element("lat"),
                Lng = (double?)x.Element("lng"),
                Availability = (string?)x.Element("availability")
            }).ToList();

            return Ok(places);
        }
    }

    public class SmartPostPlace
    {
        public string? PlaceId { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? PostalCode { get; set; }
        public string? Type { get; set; }
        public double? Lat { get; set; }
        public double? Lng { get; set; }
        public string? Availability { get; set; }
    }
}
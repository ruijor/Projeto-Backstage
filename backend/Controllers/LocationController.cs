using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using backend.Models;
using backend.Services;
using Newtonsoft.Json;

namespace backend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class LocationController : ControllerBase
    {
        private readonly LocationService _locationService;
        private readonly HttpClient _httpClient;

        public LocationController(LocationService locationService, IHttpClientFactory httpClientFactory)
        {
            _locationService = locationService;
            _httpClient = httpClientFactory.CreateClient();
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var locations = _locationService.GetAllLocation();
            return Ok(locations);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var location = _locationService.GetLocationById(id);
            if (location == null) return NotFound();
            return Ok(location);
        }

        [HttpPost]
        public async Task<IActionResult> Add(LocationPostPut location)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Chamar a API GeoAPI para preencher os outros campos
            using (var httpClient = new HttpClient())
            {
                try
                {
                    var response = await httpClient.GetStringAsync($"https://json.geoapi.pt/cp/{location.postcode}");
                    var geoData = JsonConvert.DeserializeObject<dynamic>(response);

                    if (geoData == null || geoData["Distrito"] == null)
                    {
                        return BadRequest("Código postal inválido ou não encontrado.");
                    }

                    location.district = geoData["Distrito"];
                    location.municipality = geoData["Concelho"];
                    location.locality = geoData["Localidade"];
                    location.street = geoData["partes"][0]["Artéria"] ?? string.Empty;
                }
                catch (Exception ex)
                {
                    return StatusCode(500, $"Erro ao consultar a API GeoAPI: {ex.Message}");
                }
            }

            // Salvar na bd
            _locationService.AddLocation(location);
            return CreatedAtAction(nameof(GetById), new { id = location.ID }, location);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, LocationPostPut location)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verificar se o endereço já existe na bd
            var existing = _locationService.GetLocationById(id);
            if (existing == null)
            {
                return NotFound("Endereço não encontrado.");
            }

            // Chamar a API GeoAPI para preencher os outros campos, caso o Código Postal seja fornecido
            if (!string.IsNullOrWhiteSpace(location.postcode))
            {
                using (var httpClient = new HttpClient())
                {
                    try
                    {
                        var response = await httpClient.GetStringAsync($"https://json.geoapi.pt/cp/{location.postcode}");
                        var geoData = JsonConvert.DeserializeObject<dynamic>(response);

                        if (geoData == null || geoData["Distrito"] == null)
                        {
                            return BadRequest("Código postal inválido ou não encontrado.");
                        }

                        location.district = geoData["Distrito"];
                        location.municipality = geoData["Concelho"];
                        location.locality = geoData["Localidade"];
                        location.street = geoData["partes"][0]["Artéria"] ?? string.Empty;
                    }
                    catch (Exception ex)
                    {
                        return StatusCode(500, $"Erro ao consultar a API GeoAPI: {ex.Message}");
                    }
                }
            }

            _locationService.UpdateLocation(id, location);
            return NoContent();
        }
    }
}


using APIClima.Utilidades;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Net.Http;

namespace APIClima.Controllers
{
    [ApiController]
    [Route("clima")]
    public class ClimaControllers : ControllerBase
    {
        private readonly URL url;

        public HttpClient HttpClient { get; }

        public ClimaControllers(HttpClient httpClient, URL url) 
        {
            HttpClient = httpClient;
            this.url = url;
        }       

        [HttpGet("HoyBsAs")]
        public async Task<IActionResult> Get()
        {
            string lugar = "Argentina,BuenosAires";
            string fechaInicio = DateTime.Now.ToString("yyyy-MM-dd");
            string fechaFin = DateTime.Now.ToString("yyyy-MM-dd");

            var respuesta = await HttpClient.GetAsync(url.ArmarURL(lugar, fechaInicio, fechaFin));

            if (!respuesta.IsSuccessStatusCode)
            {
                return BadRequest();
            }

            var contenido = await respuesta.Content.ReadAsStringAsync();

            return Content(contenido, "application/json");
        }

        [HttpGet("BsAsCincoDias")]
        public async Task<IActionResult> GetBsAsCincoDias()
        {
            string lugar = "Argentina,BuenosAires";
            string fechaInicio = DateTime.Now.ToString("yyyy-MM-dd");
            string fechaFin = DateTime.Now.AddDays(4).ToString("yyyy-MM-dd");

            var respuesta = await HttpClient.GetAsync(url.ArmarURL(lugar, fechaInicio, fechaFin));

            if (!respuesta.IsSuccessStatusCode)
            {
                return BadRequest();
            }

            var contenido = await respuesta.Content.ReadAsStringAsync();

            return Content(contenido, "application/json");
        }

        [HttpGet("TiempoHoy")]
        public async Task<IActionResult> Get(string lugar)
        {
            string lugarConcatenado = $"Argentina,{lugar}";
            string fechaInicio = DateTime.Now.ToString("yyyy-MM-dd");
            string fechaFin = DateTime.Now.ToString("yyyy-MM-dd");

            var respuesta = await HttpClient.GetAsync(url.ArmarURL(lugarConcatenado, fechaInicio, fechaFin));

            if (!respuesta.IsSuccessStatusCode)
            {
                return BadRequest();
            }

            var contenido = await respuesta.Content.ReadAsStringAsync();

            return Content(contenido, "application/json");
        }

        [HttpGet("TiempoCincoDias")]
        public async Task<IActionResult> GetTiempoCincoDias(string lugar)
        {
            string lugarConcatenado = $"Argentina,{lugar}";
            string fechaInicio = DateTime.Now.ToString("yyyy-MM-dd");
            string fechaFin = DateTime.Now.AddDays(4).ToString("yyyy-MM-dd");

            var respuesta = await HttpClient.GetAsync(url.ArmarURL(lugarConcatenado, fechaInicio, fechaFin));

            if (!respuesta.IsSuccessStatusCode)
            {
                return BadRequest();
            }

            var contenido = await respuesta.Content.ReadAsStringAsync();

            return Content(contenido, "application/json");
        }

        [HttpGet("TiempoPaisHoy")]
        public async Task<IActionResult> GetTiempoPaisHoy()
        {
            string lugarConcatenado = $"Argentina";
            string fechaInicio = DateTime.Now.ToString("yyyy-MM-dd");
            string fechaFin = DateTime.Now.AddDays(4).ToString("yyyy-MM-dd");

            var respuesta = await HttpClient.GetAsync(url.ArmarURL(lugarConcatenado, fechaInicio, fechaFin));

            if (!respuesta.IsSuccessStatusCode)
            {
                return BadRequest();
            }

            var contenido = await respuesta.Content.ReadAsStringAsync();

            return Content(contenido, "application/json");
        }
    }
}

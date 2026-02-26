using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PrimeiraAPI.Controllers
{
    [Route("api/statusAPI")]
    [ApiController] //Ativa validações e funcionalidades 


    public class HealthController : ControllerBase
    {
        [HttpGet()]
        public IActionResult Get()
        {
            return Ok(new
            {
                status = "UP",
                service = "Primeira API",
                date = DateTime.Now

            });
    }
    }
}
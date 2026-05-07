using Interfaccia.Json;
using Interfaccia.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Interfaccia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StandardController : ControllerBase
    {
        [HttpPost("Calcolo")]
        public ActionResult<int> Calcolo(Argomenti param)
        {
            int? risultato = 0;
            Calcolatrice calc = new Calcolatrice(param.a, param.b); //istanzio un oggetto di quella classe
            
            switch (param.Operazione)
            {
                case "+":
                    risultato = calc.Somma(); //invoco il metodo
                    break;
                case "-":
                    risultato = calc.Sottrazione();
                    break;
                default:
                    risultato = null;
                    break;
            }//switch

            return Ok(risultato);
        }//calcolo

    }
}

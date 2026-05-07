using Interfaccia.Json;
using Interfaccia.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace Interfaccia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BestPracticeController : ControllerBase
    {
        private readonly ICalcolatrice2 _calc; //copia personale del costruttore, è una variabile che contiene un riferimento a un oggetto che implementa l'interfaccia ICalcolatrice2
        public BestPracticeController (ICalcolatrice2 calc2)
        {
            _calc = calc2;
        }//costruttore

        //[HttpPost("Somma")] idem 
        [Route ("Operazione")]
        [HttpPost]
        public ActionResult<double>? Operazione(Argomenti param)
        {
            double? risultato = 0;
            

            switch (param.Operazione)
                {
                    case "+":
                        risultato = _calc.Somma(param.a,param.b); //invoco il metodo
                        break;
                    case "-":
                        risultato = _calc.Sottrazione(param.a, param.b);
                    break;
                    case "*":
                        risultato = _calc.Prodotto(param.a, param.b);
                        break;
                    case "/":
                        risultato = _calc.Divisione(param.a, param.b);
                        break;
                    //case "c":
                    //    risultato = _calc.Concatena(param.a, param.b);
                    //    break;
                default:
                        risultato = null;
                        break;
            }//switch

            return risultato;
        }//Operazione
    }
}

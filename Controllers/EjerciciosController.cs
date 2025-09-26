using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MiPrimerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EjerciciosController : ControllerBase
    {
        private static List<string> instruments = new() { "Guitarra", "Batería", "Piano" }; //ejercicio 1

        // GET: api/<EjerciciosController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return instruments; //ejercicio 2
        }

        // POST api/<EjerciciosController>
        [HttpPost]
        public ActionResult PostInstrument([FromBody] string instrument)
        {
            instruments.Add(instrument); //ejercicio 3
            return Ok($"Instrumento agregado: {instrument}");
        }

        // PUT api/instruments/5
        [HttpPut("{instrumentIndex}")]
        public ActionResult UpdateInstrument([FromRoute] int instrumentIndex, [FromBody] string newInstrument)
        {
            instruments[instrumentIndex] = newInstrument;
            return Ok($"Instrumento actualizado: {newInstrument}, en posición {instrumentIndex}");
        }

        // DELETE api/<EjerciciosController>/5 //ejercicio 5
        [HttpDelete("{id}")]
        public ActionResult DeleteInstrument([FromRoute] int instrumentIndex)
        {
            if (instrumentIndex < 0 || instrumentIndex >= instruments.Count)
            {
                return NotFound("Índice fuera de rango");
            }
            else
            {
                instruments.RemoveAt(instrumentIndex);
                return Ok($"Instrumento eliminado en posición {instrumentIndex}");
            }
        }
    }
}

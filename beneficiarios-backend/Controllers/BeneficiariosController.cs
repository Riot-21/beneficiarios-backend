using beneficiarios_backend.Models;
using beneficiarios_backend.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace beneficiarios_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BeneficiariosController : ControllerBase
    {
        private readonly IBeneficiarioService _service;

        public BeneficiariosController(IBeneficiarioService service)
        {
            _service = service;
        }

        //get
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BeneficiarioResponseDTO>>> Get()
        {
            var lista = await _service.GetAll();
            return Ok(lista);
        }

        // GET: api/Beneficiarios/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BeneficiarioResponseDTO>> Get(int id)
        {
            var b = await _service.GetById(id);
            return b == null ? NotFound() : Ok(b);
        }

        // POST: api/Beneficiarios
        [HttpPost]
        public async Task<ActionResult<BeneficiarioResponseDTO>> Post(BeneficiarioRequestDTO b)
        {
            try
            {
                var nuevo = await _service.Create(b);
                return CreatedAtAction(nameof(Get), new { id = nuevo.Id }, nuevo);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message); // si SP lanza RAISERROR
            }
        }

        // PUT: api/Beneficiarios/5
        [HttpPut("{id}")]
        public async Task<ActionResult<BeneficiarioResponseDTO>> Put(int id, BeneficiarioRequestDTO dto)
        {
            try
            {
                // Llama al service que ahora recibe un DTO
                var updated = await _service.Update(id, dto);

                if (updated == null)
                    return NotFound();

                return Ok(updated); // Retorna el DTO actualizado
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        // DELETE: api/Beneficiarios/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _service.Delete(id);
            return ok ? NoContent() : NotFound();
        }
    }
}

using beneficiarios_backend.Models;
using beneficiarios_backend.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace beneficiarios_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentosController : ControllerBase
    {
        private readonly IDocumentoService _service;

        public DocumentosController(IDocumentoService service)
        {
            _service = service;
        }

        // GET: api/Documentos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DocumentoResponseDTO>>> Get()
        {
            var lista = await _service.GetActivos();
            return Ok(lista);
        }
    }
}

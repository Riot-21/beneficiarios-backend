using beneficiarios_backend.Models;
using Microsoft.EntityFrameworkCore;

namespace beneficiarios_backend.Services
{
    public class DocumentoService : IDocumentoService
    {
        private readonly BdBeneficiariosContext _context;

        public DocumentoService(BdBeneficiariosContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<DocumentoResponseDTO>> GetActivos()
        {
            return _context.DocumentoIdentidads
                .FromSqlRaw("EXEC usp_GetDocumentosIdentidadActivos")
                .AsEnumerable()
                .Select(d => new DocumentoResponseDTO
                {
                    Id = d.Id,
                    Nombre = d.Nombre,
                    Abreviatura = d.Abreviatura,
                    Pais = d.Pais,
                    Longitud = d.Longitud,
                    SoloNumeros = d.SoloNumeros
                })
                .ToList();
        }
    }
}

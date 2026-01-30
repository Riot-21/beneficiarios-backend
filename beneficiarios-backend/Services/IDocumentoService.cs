using beneficiarios_backend.Models;

namespace beneficiarios_backend.Services
{
    public interface IDocumentoService
    {
        Task<IEnumerable<DocumentoResponseDTO>> GetActivos();
    }
}

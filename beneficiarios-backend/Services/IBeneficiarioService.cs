using beneficiarios_backend.Models;

namespace beneficiarios_backend.Services
{
    public interface IBeneficiarioService
    {
        Task<IEnumerable<BeneficiarioResponseDTO>> GetAll();
        Task<BeneficiarioResponseDTO?> GetById(int id);
        Task<BeneficiarioResponseDTO> Create(BeneficiarioRequestDTO beneficiario);
        Task<BeneficiarioResponseDTO> Update(int id, BeneficiarioRequestDTO beneficiario);
        Task<bool> Delete(int id);
    }
}

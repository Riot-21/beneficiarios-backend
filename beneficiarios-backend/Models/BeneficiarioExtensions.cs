namespace beneficiarios_backend.Models
{
    public static class BeneficiarioExtensions
    {
        // Convertir Beneficiario a DTO
        public static BeneficiarioResponseDTO ToResponseDTO(this Beneficiario b)
        {
            return new BeneficiarioResponseDTO
            {
                Id = b.Id,
                Nombres = b.Nombres,
                Apellidos = b.Apellidos,
                NumeroDocumento = b.NumeroDocumento,
                FechaNacimiento = b.FechaNacimiento,
                Sexo = b.Sexo,
                DocumentoIdentidadId = b.DocumentoIdentidadId
            };
        }

        // Convertir Request DTO a Entidad
        public static Beneficiario ToEntity(this BeneficiarioRequestDTO dto)
        {
            return new Beneficiario
            {
                Nombres = dto.Nombres,
                Apellidos = dto.Apellidos,
                DocumentoIdentidadId = dto.DocumentoIdentidadId,
                NumeroDocumento = dto.NumeroDocumento,
                FechaNacimiento = dto.FechaNacimiento,
                Sexo = dto.Sexo
            };
        }
    }
}


namespace beneficiarios_backend.Models
{
    public class BeneficiarioResponseDTO
    {
        public int Id { get; set; }
        public string Nombres { get; set; } = null!;
        public string Apellidos { get; set; } = null!;
        public string NumeroDocumento { get; set; } = null!;
        public DateOnly FechaNacimiento { get; set; }
        public string Sexo { get; set; } = null!;

        // Información del Documento de Identidad
        public int DocumentoIdentidadId { get; set; }
    }
}

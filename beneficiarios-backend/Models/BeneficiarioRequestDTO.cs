namespace beneficiarios_backend.Models
{
    public class BeneficiarioRequestDTO
    {
        public string Nombres { get; set; } = null!;
        public string Apellidos { get; set; } = null!;
        public int DocumentoIdentidadId { get; set; }
        public string NumeroDocumento { get; set; } = null!;
        public DateOnly FechaNacimiento { get; set; }
        public string Sexo { get; set; } = null!;
    }
}

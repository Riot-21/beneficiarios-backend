using System;
using System.Collections.Generic;

namespace beneficiarios_backend.Models;

public partial class Beneficiario
{
    public int Id { get; set; }

    public string Nombres { get; set; } = null!;

    public string Apellidos { get; set; } = null!;

    public int DocumentoIdentidadId { get; set; }

    public string NumeroDocumento { get; set; } = null!;

    public DateOnly FechaNacimiento { get; set; }

    public string Sexo { get; set; } = null!;

    public virtual DocumentoIdentidad DocumentoIdentidad { get; set; } = null!;
}

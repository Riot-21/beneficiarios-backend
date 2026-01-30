using beneficiarios_backend.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Text.RegularExpressions;

namespace beneficiarios_backend.Services
{
    public class BeneficiarioService : IBeneficiarioService
    {
        private readonly BdBeneficiariosContext _context;

        public BeneficiarioService(BdBeneficiariosContext context)
        {
            _context = context;
        }

        // Crear beneficiario con validaciones
        public async Task<BeneficiarioResponseDTO> Create(BeneficiarioRequestDTO beneficiario)
        {
            var doc = await _context.DocumentoIdentidads
                .FirstOrDefaultAsync(d => d.Id == beneficiario.DocumentoIdentidadId && d.Activo);

            var existeNumero = await _context.Beneficiarios
    .AnyAsync(b => b.NumeroDocumento == beneficiario.NumeroDocumento);

            if (existeNumero)
                throw new Exception("Ya existe un beneficiario con ese número de documento.");

            if (doc == null)
                throw new Exception("Documento inválido");

            if (beneficiario.NumeroDocumento.Length != doc.Longitud)
                throw new Exception($"Debe tener {doc.Longitud} caracteres");

            if (doc.SoloNumeros && !Regex.IsMatch(beneficiario.NumeroDocumento, @"^\d+$"))
                throw new Exception("Solo números permitidos");

            if (beneficiario.Sexo != "F" && beneficiario.Sexo != "M")
                throw new Exception("El sexo debe ser 'F' o 'M'.");

            var idParam = new SqlParameter("@newId", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            await _context.Database.ExecuteSqlRawAsync(@"
        EXEC usp_CreateBeneficiario
            @nombres,
            @apellidos,
            @documentoIdentidadId,
            @numeroDocumento,
            @fechaNacimiento,
            @sexo,
            @newId OUTPUT",
                new SqlParameter("@nombres", beneficiario.Nombres),
                new SqlParameter("@apellidos", beneficiario.Apellidos),
                new SqlParameter("@documentoIdentidadId", beneficiario.DocumentoIdentidadId),
                new SqlParameter("@numeroDocumento", beneficiario.NumeroDocumento),
                new SqlParameter("@fechaNacimiento", beneficiario.FechaNacimiento),
                new SqlParameter("@sexo", beneficiario.Sexo),
                idParam
            );

            var newId = (int)idParam.Value;

            var creado = await _context.Beneficiarios
                .AsNoTracking()
                .FirstAsync(b => b.Id == newId);

            return creado.ToResponseDTO();
        }



        // Eliminar beneficiario
        public async Task<bool> Delete(int id)
        {
            var beneficiario = await _context.Beneficiarios.FindAsync(id);
            if (beneficiario == null) return false;

            _context.Beneficiarios.Remove(beneficiario);
            await _context.SaveChangesAsync();
            return true;
        }

        // Obtener todos los beneficiarios con info de documento
        public async Task<IEnumerable<BeneficiarioResponseDTO>> GetAll()
        {
            var list = await _context.Beneficiarios
                .Include(b => b.DocumentoIdentidad)
                .AsNoTracking()
                .ToListAsync();

            return list.Select(b => b.ToResponseDTO()).ToList();
        }


        // Obtener por Id
        public async Task<BeneficiarioResponseDTO?> GetById(int id)
        {
            var all = await GetAll();
            return all.FirstOrDefault(b => b.Id == id);
        }

        // Actualizar beneficiario con validaciones
        public async Task<BeneficiarioResponseDTO> Update(int id, BeneficiarioRequestDTO dto)
        {
            var existe = await _context.Beneficiarios.AnyAsync(b => b.Id == id);
            if (!existe)
                throw new Exception("Beneficiario no encontrado.");

            var doc = await _context.DocumentoIdentidads
                .FirstOrDefaultAsync(d => d.Id == dto.DocumentoIdentidadId && d.Activo);

            var existeNumero = await _context.Beneficiarios
    .AnyAsync(b => b.NumeroDocumento == dto.NumeroDocumento && b.Id != id);

            if (existeNumero)
                throw new Exception("Ya existe otro beneficiario con ese número de documento.");

            if (doc == null)
                throw new Exception("Documento de identidad no válido.");

            if (dto.NumeroDocumento.Length != doc.Longitud)
                throw new Exception($"El número de documento debe tener {doc.Longitud} caracteres.");

            if (doc.SoloNumeros && !Regex.IsMatch(dto.NumeroDocumento, @"^\d+$"))
                throw new Exception("El número de documento debe contener solo números.");

            if (dto.Sexo != "F" && dto.Sexo != "M")
                throw new Exception("El sexo debe ser 'F' o 'M'.");

            try
            {
                await _context.Database.ExecuteSqlInterpolatedAsync($@"
                    EXEC usp_UpdateBeneficiario
                        @id={id},
                        @nombres={dto.Nombres},
                        @apellidos={dto.Apellidos},
                        @documentoIdentidadId={dto.DocumentoIdentidadId},
                        @numeroDocumento={dto.NumeroDocumento},
                        @fechaNacimiento={dto.FechaNacimiento},
                        @sexo={dto.Sexo}");

                var updated = dto.ToEntity();
                updated.Id = id;
                updated.DocumentoIdentidad = doc;

                return updated.ToResponseDTO();
            }
            catch (DbUpdateException ex)
            {
                throw new Exception("Error al actualizar beneficiario: " + ex.Message);
            }
        }
    }
}


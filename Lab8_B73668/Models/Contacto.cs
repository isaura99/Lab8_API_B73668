using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab8_B73668.Models;

public class Contacto
{
    private const int LongitudMaximaNombre = 100;
    private const int LongitudMaximaContacto = 200;

    public int Id { get; set; }

    [Required]
    [MaxLength(LongitudMaximaNombre)]
    public string Nombre { get; set; } = string.Empty;

    // Se llama ContactoInfo en C# para no chocar con el nombre de la entidad,
    // pero se persiste en la columna "Contacto" segun el requerimiento.
    [Required]
    [MaxLength(LongitudMaximaContacto)]
    [Column("Contacto")]
    public string ContactoInfo { get; set; } = string.Empty;
}

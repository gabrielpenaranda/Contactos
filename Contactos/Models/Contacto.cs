using System;
using System.ComponentModel.DataAnnotations;

namespace Contactos.Models;

public class Contacto
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100, ErrorMessage = "El nombre no puede exceder los 100 caracteres")]
    public string Nombre { get; set; }

    [Required(ErrorMessage = "El correo es obligatorio")]
    [EmailAddress(ErrorMessage = "El formato de correo no es válido")]
    [StringLength(150, ErrorMessage = "El correo no puede exceder los 150 caracteres")]
    public string Correo { get; set; }

    [Required(ErrorMessage = "El teléfono es obligatorio")]
    [Phone(ErrorMessage = "El formato de teléfono no es válido")]
    [StringLength(20, ErrorMessage = "El teléfono no puede exceder los 20 caracteres")]
    public string Telefono { get; set; }

    [StringLength(250, ErrorMessage = "La dirección no puede exceder los 250 caracteres")]
    public string? Direccion { get; set; }


}

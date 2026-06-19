using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CrudNet7MVC.Models
{
    public class Contacto
    {
        [Key]
        public int IdContacto { get; set; }

        [Required(ErrorMessage = "⚠️ El nombre es obligatorio")]
        [StringLength(60, MinimumLength = 2, ErrorMessage = "⚠️ El nombre debe tener entre 2 y 60 caracteres")]
        [Display(Name = "Nombre Completo")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "⚠️ El teléfono fijo es obligatorio")]
        [StringLength(8, MinimumLength = 8, ErrorMessage = "⚠️ El teléfono fijo debe tener exactamente 8 dígitos")]
        [Phone(ErrorMessage = "⚠️ Solo se permiten números")]
        [Display(Name = "Teléfono Fijo")]
        public string TelefonoFijo { get; set; } = string.Empty;

        [Required(ErrorMessage = "⚠️ El teléfono móvil es obligatorio")]
        [StringLength(8, MinimumLength = 8, ErrorMessage = "⚠️ El teléfono móvil debe tener exactamente 8 dígitos")] 
        [Phone(ErrorMessage = "⚠️ Solo se permiten números")]
        [Display(Name = "Teléfono Móvil")]
        public string TelefonoMovil { get; set; } = string.Empty;

        [Required(ErrorMessage = "⚠️ El correo electrónico es obligatorio")]
        [EmailAddress(ErrorMessage = "⚠️ Formato de correo no válido")]
        [StringLength(100, ErrorMessage = "⚠️ El correo no puede exceder 100 caracteres")]
        [Display(Name = "Correo Electrónico")]
        public string Correo { get; set; } = string.Empty;

        [Display(Name = "Fecha de Creación")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm:ss}")]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}
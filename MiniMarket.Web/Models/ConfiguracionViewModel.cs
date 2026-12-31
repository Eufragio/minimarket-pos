using System.ComponentModel.DataAnnotations;

namespace MiniMarket.Web.Models
{
    public class ConfiguracionViewModel
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [Display(Name = "Razón Social / Nombre")]
        public string NombreEmpresa { get; set; } = "MiniMarket Pro";

        [Display(Name = "RTN")]
        [Required(ErrorMessage = "El RTN es obligatorio")]
        [StringLength(14, MinimumLength = 14, ErrorMessage = "El RTN debe tener 14 dígitos")]
        public string Ruc { get; set; } = "00000000000000";

        [Required]
        [Display(Name = "Dirección Fiscal")]
        public string Direccion { get; set; } = "Av. Principal 123 - Centro";

        public string Telefono { get; set; } = "(01) 555-0100";

        [Required]
        [EmailAddress]
        [Display(Name = "Email de Contacto")]
        public string EmailContacto { get; set; } = "admin@minimarket.com";

        [Required]
        [Range(0, 100)]
        [Display(Name = "Porcentaje de ISV")]
        public decimal IgvPorcentaje { get; set; } = 15.00m;

        [Display(Name = "Símbolo de Moneda")]
        public string MonedaSimbolo { get; set; } = "L";
    }
}
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TareaS4.Models.Entidades
{
    public class ZoologicoModel
    {
        [Key]
        public int ZooId { get; set; }

        [Required(ErrorMessage = "El nombre del zoológico es requerido")]
        [Display(Name = "Nombre del Zoológico")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La ciudad es requerida")]
        [Display(Name = "Ciudad")]
        public string Ciudad { get; set; }

        [Required(ErrorMessage = "El país es requerido")]
        [Display(Name = "País")]
        public int PaisId { get; set; }

        [ForeignKey("PaisId")]
        public PaisModel Pais { get; set; }

        [Display(Name = "Tamaño (m²)")]
        public double Tamano { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Presupuesto Anual ($)")]
        public decimal PresupuestoAnual { get; set; }

        public ICollection<AnimalModel> Animales { get; set; } = new List<AnimalModel>();
    }
}

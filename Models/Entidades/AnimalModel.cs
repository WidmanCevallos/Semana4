using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using TareaS4.Models;
namespace TareaS4.Models.Entidades
{
    public class AnimalModel
    {
        [Key]
        public int AnimalId { get; set; }

        [Required]
        [Display(Name = "Especie")]
        public int EspecieId { get; set; }

        [ForeignKey("EspecieId")]
        public EspecieModel Especie { get; set; }

        [Required]
        [Display(Name = "Sexo")]
        public string Sexo { get; set; }

        [Display(Name = "Año de Nacimiento")]
        public int AnioNacimiento { get; set; }

        [Required]
        [Display(Name = "País de Origen")]
        public int PaisId { get; set; }

        [ForeignKey("PaisId")]
        public PaisModel PaisOrigen { get; set; }

        [Required]
        [Display(Name = "Continente")]
        public int ContinenteId { get; set; }

        [ForeignKey("ContinenteId")]
        public ContinenteModel Continente { get; set; }

        [Required]
        [Display(Name = "Zoológico De")]
        public int ZooId { get; set; }

        [ForeignKey("ZooId")]
        public ZoologicoModel Zoologico { get; set; }
    }
}

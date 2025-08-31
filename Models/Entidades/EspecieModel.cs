using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TareaS4.Models.Entidades
{
    public class EspecieModel
    {
        [Key]
        public int EspecieId { get; set; }

        [Required(ErrorMessage = "El nombre vulgar es obligatorio")]
        [Display(Name = "Nombre Vulgar")]
        public string NombreVulgar { get; set; }

        [Required(ErrorMessage = "El nombre científico es obligatorio")]
        [Display(Name = "Nombre Científico")]
        public string NombreCientifico { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una familia")]
        [Display(Name = "Familia")]
        public int? FamiliaId { get; set; }  

        [ForeignKey("FamiliaId")]
        public FamiliaModel Familia { get; set; }

        [Display(Name = "¿En Peligro de Extinción?")]
        public bool EnPeligroExtincion { get; set; }

        public ICollection<AnimalModel> Animales { get; set; } = new List<AnimalModel>();
    }
}


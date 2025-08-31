using System.ComponentModel.DataAnnotations;

namespace TareaS4.Models.Entidades
{
    public class ContinenteModel
    {
        [Key]
        public int ContinenteId { get; set; }

        [Required]
        [Display(Name = "Nombre del Continente")]
        public string Nombre { get; set; }

        public ICollection<AnimalModel> Animales { get; set; } = new List<AnimalModel>();
    }
}

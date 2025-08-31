using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TareaS4.Models.Entidades
{
    public class PaisModel
    {
        [Key]
        public int PaisId { get; set; }

        [Required]
        [Display(Name = "Nombre del País")]
        public string Nombre { get; set; }

        public ICollection<ZoologicoModel> Zoologicos { get; set; } = new List<ZoologicoModel>();
        public ICollection<AnimalModel> Animales { get; set; } = new List<AnimalModel>();
    }
}

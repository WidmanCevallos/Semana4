using System.ComponentModel.DataAnnotations;

namespace TareaS4.Models.Entidades
{
    public class FamiliaModel
    {
        [Key]
        public int FamiliaId { get; set; }

        [Required]
        [Display(Name = "Nombre de la Familia")]
        public string Nombre { get; set; }

        public ICollection<EspecieModel> Especies { get; set; } = new List<EspecieModel>();
    }
}

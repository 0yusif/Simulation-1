using System.ComponentModel.DataAnnotations;

namespace RealSimulation1.Models
{
    public class Worker : BaseEntity
    {
        [Required(ErrorMessage ="melumat olmalidir")]
        [MinLength(1)]
        [MaxLength(30)]
        public string Name { get; set; }
        [Required(ErrorMessage = "melumat olmalidir")]
        [MinLength(1)]
        [MaxLength(30)]
        public string Job { get; set; }
        public string Image { get; set; }
    }
}

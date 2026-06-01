using System.ComponentModel.DataAnnotations;

namespace RealSimulation1.ViewModels.Worker
{
    public class CreateVM
    {
        [Required(ErrorMessage = "melumat olmalidir")]
        [MinLength(1)]
        [MaxLength(30)]
        public string Name { get; set; }
        [Required(ErrorMessage = "melumat olmalidir")]
        [MinLength(1)]
        [MaxLength(30)]
        public string Job { get; set; }
        public IFormFile Photo { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace Ikea.Pl.ViewModels.DepartmrntVms
{
    public class DepartmrntViewModel
    {
        public int ID { get; set; }
        [Required (ErrorMessage = "Name Is Required")]
        public string Name { get; set; }
        public string? Description { get; set; }
        [Required(ErrorMessage = "Code Is Required")]
        public string Code { get; set; }
    }
}

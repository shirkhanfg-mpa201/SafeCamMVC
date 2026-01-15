using System.ComponentModel.DataAnnotations;

namespace SafeCamMVC.ViewModels.BranchViewModels
{
    public class BranchUpdateVM
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
    }
}

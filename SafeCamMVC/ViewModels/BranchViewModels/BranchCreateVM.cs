using System.ComponentModel.DataAnnotations;

namespace SafeCamMVC.ViewModels.BranchViewModels
{
    public class BranchCreateVM
    {
        [Required]
        public string Name { get; set; }
    }
}

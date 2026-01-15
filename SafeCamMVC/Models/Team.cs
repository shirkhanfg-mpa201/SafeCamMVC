using SafeCamMVC.Models.Common;

namespace SafeCamMVC.Models
{
    public class Team: BaseEntity
    {

        public string FullName { get; set; }

        public string ImageUrl { get; set; }


        public Branch Branch { get; set; }

        public int BranchId { get; set; }
    }
}

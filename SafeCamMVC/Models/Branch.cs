using SafeCamMVC.Models.Common;

namespace SafeCamMVC.Models
{
    public class Branch: BaseEntity
    {

        public string Name { get; set; }

        public ICollection<Team> Teams { get; set; }
    }
}

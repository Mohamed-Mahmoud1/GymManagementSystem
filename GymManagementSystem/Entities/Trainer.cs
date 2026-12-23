using GymManagementSystem.Entities.Enums;

namespace GymManagementSystem.Entities
{
    public class Trainer:GymUser
    {
        public DateTime HireDate { get; set; }

        public Specialty Specialty { get; set; }
    }
}

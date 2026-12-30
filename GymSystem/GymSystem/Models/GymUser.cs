using GymSystem.Enums;

namespace GymSystem.Models
{
    public class GymUser : BaseEntity
    {
        public string Name { get; set; }
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public DateOnly DateOfBirth { get; set; }
        public Address Address { get; set; }
        public Gender Gender { get; set; }

        


    }
}

using PetShelter.Domain.Types;

namespace PetShelter.Domain.Dtos.Request
{
    public class CreatePetRequest
    {
        public string Name { get; set; } = "";
        public PetTypeEnum Type { get; set; }
        public ConditionTypeEnum Condition { get; set; }
        public PetStatusTypeEnum Status { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}

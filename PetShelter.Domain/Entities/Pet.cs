using PetShelter.Domain.Types;

namespace PetShelter.Domain.Entities
{
    public class Pet
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public PetTypeEnum Type { get; private set; }

        public Pet(string name, string description, PetTypeEnum type)
        {
            Id = Guid.NewGuid();
            Name = name;
            Description = description;
            Type = type;
        }
    }
}

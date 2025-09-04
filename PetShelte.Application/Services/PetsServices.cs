using PetShelter.Domain.Dtos.Request;
using PetShelter.Domain.Interfaces;
using PetShelter.Domain.Mapping;

namespace PetShelte.Application.Services
{
    public class PetsServices : IPetsServices
    {
        //private readonly 
        public PetsServices() { }
        public Task CreatePet(CreatePetRequest request)
        {
            var pet = request.MapToPet();
            return Task.FromResult(pet);
        }

        public Task DeletePet(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task GetPet(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task GetPets()
        {
            throw new NotImplementedException();
        }
    }
}

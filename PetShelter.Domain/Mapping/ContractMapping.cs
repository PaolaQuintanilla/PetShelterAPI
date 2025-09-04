using PetShelter.Domain.Dtos.Request;
using PetShelter.Domain.Entities;

namespace PetShelter.Domain.Mapping
{
    public static class ContractMapping
    {
        public static Pet MapToPet(this CreatePetRequest request)
        {
            return new Pet(request.Name, request.Description, request.Type);
        }
    }
}

using PetShelter.Domain.Dtos.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetShelter.Domain.Interfaces
{
    public interface IPetsServices
    {
        public Task GetPets();
        public Task GetPet(Guid id);
        public Task CreatePet(CreatePetRequest pet);
        public Task DeletePet(Guid id);
    }
}

using Microsoft.AspNetCore.Mvc;
using PetShelter.Domain.Dtos.Request;
using PetShelter.Domain.Dtos.Response;
using PetShelter.Domain.Interfaces;

namespace PetShelter.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PetsController : ControllerBase
    {
        private readonly IPetsServices _service;
        public PetsController(IPetsServices service) 
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PetResponse>>> GetPets()
        {

            return Ok(new List<PetResponse>());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PetResponse>> GetPet(string id)
        {
            return Ok(new PetResponse());
        }

        [HttpPost]
        public async Task<IActionResult> CreatePet(CreatePetRequest createPet)
        {
            var result = _service.CreatePet(createPet);
            if (result == null)
            {
                return BadRequest();
            }
            //return StatusCode(201);
            return Created($"api/pets/{result.Id}", result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePet(string id)
        {
            await _service.DeletePet(Guid.Parse(id));
            return Ok();
        }
    }
}

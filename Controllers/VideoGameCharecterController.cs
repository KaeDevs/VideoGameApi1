using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;
using VideoGameApi.Models;
using VideoGameApi.Service;

namespace VideoGameApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideoGameCharecterController(IVideoGameCharecterService service) : ControllerBase
    {

        
        [HttpGet]
        public async Task<ActionResult<List<Charecter>>> GetCharecter()
        {
            return await service.GetCharectersAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Charecter> >GetcharById(int id)
        {
            var charecter = await service.GetCharecterByIDAsync(id);
            if(charecter == null)
            {
                return NotFound();
            }
            return  Ok(charecter);
        }
            
    }
}

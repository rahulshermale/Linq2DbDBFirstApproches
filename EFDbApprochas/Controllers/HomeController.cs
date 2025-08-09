using DataModel;
using Microsoft.AspNetCore.Mvc;
using EFDbApprochas.Models;
using LinqToDB;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace EFDbApprochas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        private readonly MyCrudAppDbDb _context;
        public HomeController(MyCrudAppDbDb context)
        {
            _context = context;
        }
        // GET: api/<HomeController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Farm>>> Get()
        {
             var employees = await _context.Farms.ToListAsync();
            return Ok(employees);
        
        }

        // GET api/<HomeController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<HomeController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<HomeController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<HomeController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}

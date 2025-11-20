using Microsoft.AspNetCore.Mvc;
using תיווך_דירות.entities;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace תיווך_דירות.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NurseController : ControllerBase
    {
        public List<Nurse> nurses = new();
      
   

        // GET: api/<AgentController>
        [HttpGet]
        public IEnumerable<Nurse> Get()
        {
            return nurses;
        }

        // GET api/<AgentController>/5
        [HttpGet("{name}")]
        public ActionResult Get(string name)
        {
            var res = nurses.FirstOrDefault(a => a.name == name);
            if (res == null)
            {
                return NotFound();
            }
            return Ok(res);
        }

        // POST api/<AgentController>
        [HttpPost]
        public void Post(Nurse agent)
        {
            nurses.Add(agent);
        }

        // PUT api/<AgentController>/5
        [HttpPut("{id}")]
        public void Put(int id, Nurse nurse)
        {
            nurses = nurses.Select(a =>
            {
                if (a.id == id)
                {
                    a.name = nurse.name;
                    a.email = nurse.email;
                    a.Status = nurse.Status;
                }
                return a;
            }).ToList();
        }

        // DELETE api/<AgentController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            nurses.Select(a =>
            {
            if (a.id == id)
            {
                a.Status = 0;
            }
            return a; 
            }
        ).ToList();
        }
    }
}

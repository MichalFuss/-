using Microsoft.AspNetCore.Mvc;
using תיווך_דירות.entities;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace תיווך_דירות.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentController : ControllerBase
    {
        List<Appointment> appointments = new();
        // GET: api/<AppointmentController>
        [HttpGet]
        public IEnumerable<Appointment> Get()
        {
            return appointments;
        }

        // GET api/<AppointmentController>/5
        [HttpGet("{id}")]
        public ActionResult Get(int id)
        {
            var res = appointments.Where(a => a.Id == id);
            if (res ==null)
            {
                return NotFound();
            }
            return Ok(res);
        }
        [HttpGet("{date}")]
        public ActionResult Get(DateTime date)
        {
            var res = appointments.FirstOrDefault(a => a.Date == date);
            if (res == null)
            {
                return NotFound();
            }
            return Ok(res);
        }
        [HttpGet("{nurse}")]
        public ActionResult Get(Nurse nurse)
        {
            var res = appointments.FirstOrDefault(a => a.nurse == nurse);
            if (res == null)
            {
                return NotFound();
            }
            return Ok(res);
        }
        [HttpGet("{customer}")]
        public ActionResult Get(Customer customer)
        {
            var res = appointments.FirstOrDefault(a => a.Customer == customer);
            if (res == null) 
            {
                return NotFound();
            }
            return Ok(res);
        }
        // POST api/<AppointmentController>
        [HttpPost]
        public void Post(Appointment appointment)
        {
            appointments.Add(appointment);
        }

        // PUT api/<AppointmentController>/5
        [HttpPut("{id}")]
        public void Put(int id, Appointment appointment)
        {
            appointments = appointments.Select(a =>
            {
                if (a.Id == id)
                {
                    a.Date = appointment.Date;
                    a.Location = appointment.Location;
                    a.nurse = appointment.nurse;
                    a.Customer = appointment.Customer;
                }
                return a;
            }).ToList();
        }

        // DELETE api/<AppointmentController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            appointments.RemoveAll(a => a.Id == id);
        }
    }
}

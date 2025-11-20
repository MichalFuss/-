using Microsoft.AspNetCore.Mvc;
using תיווך_דירות.entities;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace תיווך_דירות.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        // List<Customer> customers = new();
        List<Customer> customers = new List<Customer> {
    new Customer( 1,"@","A", "050" )
};

        // GET: api/<CustomerController>
        [HttpGet]
        public IEnumerable<Customer> Get()
        {
            return customers;
        }

        // GET api/<CustomerController>/5
        [HttpGet("{id}")]
        public ActionResult Get(int id)
        {
            var res = customers.FirstOrDefault(c => c.Id == id);
            if (res == null)
            {
                return NotFound();
            }
            return Ok(res);
        }

        // POST api/<CustomerController>
        [HttpPost]
        public void Post(Customer customer)
        {
            customers.Add(customer);
        }

        // PUT api/<CustomerController>/5
        [HttpPut("{id}")]
        public void Put(int id,Customer customer)
        {
            customers = customers.Select(c =>
            {
                if (c.Id == id)
                {
                    c.Name = customer.Name;
                    c.PhoneNumber = customer.PhoneNumber;
                    c.Email = customer.Email;
                }
                return c;
            }).ToList();
        }

        // DELETE api/<CustomerController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            customers.RemoveAll(c => c.Id == id);
        }
    }
}

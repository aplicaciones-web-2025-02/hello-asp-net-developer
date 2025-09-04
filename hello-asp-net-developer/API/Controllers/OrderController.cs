using API.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        // GET: api/<OrderController>
        [HttpGet]
        public IActionResult Get()
        {
            List<ProductResponse> products = new List<ProductResponse>();
            products.Add(new ProductResponse(1,"Shoes",90,190));
            products.Add(new ProductResponse(2,"Tshir",78,65));
            products.Add(new ProductResponse(3,"pants",87,65));
            products.Add(new ProductResponse(4,"bags",45,65));
            products.Add(new ProductResponse(5,"test",65,65));
            
            return Ok(products); 
        }

        // GET api/<OrderController>/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            List<ProductResponse> products = new List<ProductResponse>();
            products.Add(new ProductResponse(1,"Shoes",90,190));
            products.Add(new ProductResponse(2,"Tshir",78,65));
            products.Add(new ProductResponse(3,"pants",87,65));
            products.Add(new ProductResponse(4,"bags",45,65));
            products.Add(new ProductResponse(5,"test",65,65));
            
            
            var result = products.FirstOrDefault(x => x.Id == id);
            
            if (result == null)
                NotFound("product not found");
            
            return Ok(result); 
        }

        // POST api/<OrderController>
        [HttpPost]
        public IActionResult Post([FromBody] ProductRequest request)
        {
            try
            {
                
                //throw new Exception("not enough storage to save product");
                if (request.Price < 10)
                {
                    return BadRequest("Invalid price value less than 10");
                }

                //return StatusCode(201);

                return Created("api/order",4);
                return Ok(); ///return StatusCode(200);
            }
            catch (Exception ex)
            {
                return StatusCode(507, ex.Message);
            }
        }

        // PUT api/<OrderController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] ProductRequest value)
        {
        }

        // DELETE api/<OrderController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}

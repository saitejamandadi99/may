using Contact_User_Web_Api.Model;
using Contact_User_Web_Api.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace Contact_User_Web_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactDetailController : ControllerBase
    {
        private readonly IContactDetailsService _service;
        public ContactDetailController(IContactDetailsService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            return Ok(await _service.GetContactDetails());
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] Contact_Details contactDetail)
        {
            var result = await _service.AddContactDetail(contactDetail);
            if (result == null)
            {
                return BadRequest("Contact is inactive cannot add a contact detail");
            }
            return CreatedAtAction("GetContactDetailById", new { id = result.Contact_Details_Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> PutContactDetail([FromRoute] int id, [FromBody] Contact_Details contactDetail)
        {
            var result = await _service.UpdateContactDetail(id, contactDetail);
            if (result == null)
            {
                return BadRequest("Contact is inactive so cannot update the details");
            }
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteContactDetail([FromRoute] int id)
        {
            var result = await _service.DeleteContactDetails(id);
            if (result)
            {
                return Ok("contact Deleted details");
            }
            else
            {
                return BadRequest("Cannot delete the contact details");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetContactDetailById([FromRoute] int id)
        {
            var result = await _service.GetContactDetailsById(id);
            if (result == null)
            {
                return NotFound("Contact Details Not Found");
            }
            return Ok(result);
        }
    }
}

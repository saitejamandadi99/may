using Contact_User_Web_Api.Model;
using Contact_User_Web_Api.Repository;
using Contact_User_Web_Api.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Contact_User_Web_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactController : ControllerBase
    {
        private readonly IContactService _contactService;

        public ContactController(IContactService contactService)
        {
            _contactService = contactService;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var contacts =await _contactService.GetContacts();
            return Ok(contacts);
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] Contact contact) 
        {
            if (ModelState.IsValid)
            {
                var result = await _contactService.AddContact(contact);
                if(result == null)
                {
                    return BadRequest("User is not active or not a admin");
                }
                else
                {
                    return CreatedAtAction("GetContactById",new { id = result.ContactId }, result);
                }
            }
            return BadRequest("Cannot Add Contact");
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> PutContact([FromRoute] int id, [FromBody] Contact contact)
        {
            if (ModelState.IsValid)
            {
                var updateContact= await _contactService.UpdateContact(id, contact);
                if(updateContact == null)
                {
                    return NotFound("cannot update due to user is not active or contact is not found or user is not a admin");
                }
                return Ok(updateContact);
            }
            return BadRequest("Cannot update the contact");

        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetContactById([FromRoute] int id)
        {
            var contact = await _contactService.GetContactById(id);
            if(contact == null)
            {
                return NotFound("Couldn't find the contact with id: " + id);
            }
            return Ok(contact);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteContact([FromRoute]int id)
        {
            var contact = await _contactService.DeleteContact(id);
            if (contact)
            {
                return Ok("Contact marked inactive");
            }
            return BadRequest("Couldn't find the contact with id: " + id);

        }


    }
}

using Contact_User_Web_Api.Data;
using Contact_User_Web_Api.Model;
using Microsoft.EntityFrameworkCore;

namespace Contact_User_Web_Api.Repository
{
    public class ContactDetailsRepository : IContactDetailsRepository
    {

        private readonly DatabaseContext _context;

        public ContactDetailsRepository(DatabaseContext context)
        {
            _context = context;
        }


        public async Task<Contact_Details> AddContactDetail(Contact_Details contactDetails)
        {
             _context.Contact_Details.Add(contactDetails);
            await _context.SaveChangesAsync();
            return contactDetails;
        }

        public async Task<bool> DeleteContactDetails(int contactDetailsId)
        {
            var contactDetail = await GetContactDetailsById(contactDetailsId);
            if(contactDetail == null)
            {
                return false;
            }
            _context.Contact_Details.Remove(contactDetail);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Contact_Details>> GetContactDetails()
        {
            var contactDetails = await _context.Contact_Details.ToListAsync();
            return contactDetails;
        }

        public async Task<IEnumerable<Contact_Details>> GetContactDetailsByContact(int contactId)
        {
            var contactDetailsById = await _context.Contact_Details.Include(c=>c.Contact.ContactId == contactId).ToListAsync();
            return contactDetailsById;
        }

        public async Task<Contact_Details> GetContactDetailsById(int contactDetailsId)
        {
            var contactDetail = await _context.Contact_Details.FindAsync(contactDetailsId);
            return contactDetail;
        }

        public async Task<Contact_Details>? UpdateContactDetail(int contactDetailId, Contact_Details contactDetails)
        {
            var existingContactDetail = await _context.Contact_Details.FindAsync(contactDetailId);
            if(existingContactDetail != null)
            {
                _context.Update(existingContactDetail).CurrentValues.SetValues(contactDetails);
                await _context.SaveChangesAsync();
                return existingContactDetail;
            }
            return null;
        }
    }
}

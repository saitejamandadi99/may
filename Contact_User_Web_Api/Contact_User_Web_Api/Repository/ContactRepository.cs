using Contact_User_Web_Api.Data;
using Contact_User_Web_Api.Model;
using Microsoft.EntityFrameworkCore;

namespace Contact_User_Web_Api.Repository
{
    public class ContactRepository : IContactRepository
    {

        private readonly DatabaseContext _context;
        public ContactRepository(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<Contact> AddContact(Contact contact)
        {
            _context.Contacts.Add(contact);
            await _context.SaveChangesAsync();
            return contact;
        }

        public async Task<bool> DeleteContact(int id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if(contact == null)
            {
                return false;
            }
            contact.isActive = false;
            _context.Contacts.Update(contact);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Contact> GetContactById(int id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            return contact;
        }

        public async Task<IEnumerable<Contact>> GetContacts()
        {
            var contacts = await _context.Contacts.ToListAsync();
            return contacts;
        }

        public async Task<Contact> UpdateContact(int id, Contact contact)
        {
            var existingContact = await _context.Contacts.FindAsync(id);
            if (existingContact != null)
            {
                 _context.Entry(existingContact).CurrentValues.SetValues(contact);
                await _context.SaveChangesAsync();
                return existingContact;
            }
            return null;
            
        }
    }
}

using Contact_User_Web_Api.Model;
using Contact_User_Web_Api.Repository;

namespace Contact_User_Web_Api.Services
{
    public class ContactService : IContactService
    {
        private readonly IUserRepository _userRepo;
        private readonly IContactRepository _contactRepo;

        public ContactService(IUserRepository userRepo , IContactRepository contactRepository)
        {
            _userRepo = userRepo;
            _contactRepo = contactRepository;
        }
        public async Task<Contact> AddContact(Contact contact)
        {
            var user =await _userRepo.GetById(contact.UserId);
            if (user != null && user.isActive && user.isAdmin)
            {
               return await _contactRepo.AddContact(contact);
            }
            return null;
        }

        public async Task<bool> DeleteContact(int id)
        {
            var contact = await _contactRepo.GetContactById(id);
            if (contact == null)
            {
                return false;
            }
            var user = await _userRepo.GetById(contact.UserId);
            if (user != null && user.isActive && user.isAdmin)
            {
                var result = await _contactRepo.DeleteContact(id);
                return result ;
            }
            return false;

        }

        public async Task<Contact> GetContactById(int id)
        {
            var contact = await _contactRepo.GetContactById(id);
            return contact;
        }

        public async Task<IEnumerable<Contact>> GetContacts()
        {
            var contacts = await _contactRepo.GetContacts();
            return contacts;
        }

        public async Task<Contact> UpdateContact(int id, Contact contact)
        {
            var existingContact = await _contactRepo.GetContactById(id);
            if (existingContact == null)
            {
                return null;
            }
            var user = await _userRepo.GetById(existingContact.UserId);
            if (user == null && !user.isAdmin && !user.isActive)
            {
                return null;
            }
            return await _contactRepo.UpdateContact(id, contact);
        }
    }
}

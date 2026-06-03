using Contact_User_Web_Api.Model;

namespace Contact_User_Web_Api.Repository
{
    public interface IContactRepository
    {
        Task<IEnumerable<Contact>> GetContacts();

        Task<Contact> AddContact(Contact contact);

        Task<Contact> UpdateContact(int id, Contact contact);
        Task<Contact> GetContactById(int id);
        Task<bool> DeleteContact(int id);

    }
}

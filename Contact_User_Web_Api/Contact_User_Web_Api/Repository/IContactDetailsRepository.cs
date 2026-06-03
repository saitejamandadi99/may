using Contact_User_Web_Api.Model;

namespace Contact_User_Web_Api.Repository
{
    public interface IContactDetailsRepository
    {

        Task<IEnumerable<Contact_Details>> GetContactDetails();

        Task<Contact_Details> AddContactDetail(Contact_Details contactDetails);
        Task<Contact_Details>? UpdateContactDetail(int contactDetailId, Contact_Details contactDetails);

        Task<Contact_Details> GetContactDetailsById(int contactDetailsId);

        Task<bool> DeleteContactDetails(int contactDetailsId);

        Task<IEnumerable<Contact_Details>> GetContactDetailsByContact(int contactId);

    }
}

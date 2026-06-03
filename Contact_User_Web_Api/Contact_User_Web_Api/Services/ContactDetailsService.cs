using Contact_User_Web_Api.Model;
using Contact_User_Web_Api.Repository;

namespace Contact_User_Web_Api.Services
{
    public class ContactDetailsService : IContactDetailsService
    {
        private readonly IContactDetailsRepository _detailRepo;
        private readonly IContactRepository _contactRepo;
        private readonly IUserRepository _userRepo;

        public ContactDetailsService( IContactRepository contactRepo, IContactDetailsRepository contactDetailsRepo, IUserRepository userRepo)
        {
            _detailRepo = contactDetailsRepo;
            _contactRepo = contactRepo;
            _userRepo = userRepo;
        }
        public async Task<Contact_Details> AddContactDetail(Contact_Details contactDetails)
        {
            var contact = await _contactRepo.GetContactById(contactDetails.ContactId);
            if (contact != null && contact.isActive)
            {
                var user = await _userRepo.GetById(contact.UserId);
                if(user != null && user.isActive && user.isAdmin)
                {
                    return await _detailRepo.AddContactDetail(contactDetails);
                }
                return null; //returns if the user is not active or si not admin
            }
            return null;
        }

        public async Task<bool> DeleteContactDetails(int contactDetailsId)
        {
            var contactDetail = await _detailRepo.GetContactDetailsById(contactDetailsId);
            if (contactDetail == null)
            {
                return false;
            }
            var contact = await _contactRepo.GetContactById(contactDetail.ContactId);
            if (contact != null && contact.isActive)
            {
                var user = await _userRepo.GetById(contact.UserId);
                if(user != null && user.isActive && user.isAdmin)
                {
                    var result = await _detailRepo.DeleteContactDetails(contactDetailsId);
                    return result;
                }
                return false; 
            }
            return false;
        }

        public async Task<IEnumerable<Contact_Details>> GetContactDetails()
        {
            var contactDetails = await _detailRepo.GetContactDetails();
            return contactDetails;
        }

        public async Task<IEnumerable<Contact_Details>> GetContactDetailsByContact(int contactId)
        {
            var contact = await _contactRepo.GetContactById(contactId);
            if(contact == null || !contact.isActive)
            {
                return null;
            }
            var contactDetails = await _detailRepo.GetContactDetailsByContact(contactId);
            return contactDetails;
        }

        public async Task<Contact_Details> GetContactDetailsById(int contactDetailsId)
        {
            var contactDetail = await _detailRepo.GetContactDetailsById(contactDetailsId);
            return contactDetail;
        }

        public async Task<Contact_Details>? UpdateContactDetail(int contactDetailId, Contact_Details contactDetails)
        {
            var existingContactDetail = await _detailRepo.GetContactDetailsById(contactDetailId);
            if (existingContactDetail == null)
            {
                return null;
            }
            var contact = await _contactRepo.GetContactById(existingContactDetail.ContactId);
            if (contact == null || !contact.isActive)
            {
                return null;
            }
            return await _detailRepo.UpdateContactDetail(contactDetailId, contactDetails);
        }
    }
}

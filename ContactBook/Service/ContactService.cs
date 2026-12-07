using ContactBook.Entities;
using ContactBook.Entities;
using ContactBook.Interface.Repositories;
using ContactBook.Interface.Service;

namespace ContactBook.Service
{
    public class ContactService : IContactService
    {
        private readonly AppDbContext _context;
        private readonly IContactRepo _contactRepository;

        public ContactService(AppDbContext context, IContactRepo contactRepository)
        {
            _context = context;
            _contactRepository = contactRepository;
        }

        public Contact Add(Contact contact)
        {
            var newContact = new Contact
            {
                FirstName = contact.FirstName,
                LastName = contact.LastName,
                Email = contact.Email,
                Phone = contact.Phone,
                FullName = $"{contact.FirstName} {contact.LastName}"
            };

            return _contactRepository.Add(newContact);
        }

        public bool Delete(int id)
        {
            var contact = _contactRepository.GetById(id);
            if (contact == null)
            {
                return false;
            }

            return _contactRepository.Delete(contact);
        }

        public List<Contact> GetAll()
        {
            return _contactRepository.GetAll();
        }

        public Contact GetById(int id)
        {
            return _contactRepository.GetById(id) ?? new Contact();
        }

        public Contact Update(Contact contact)
        {
            var entity = _contactRepository.GetById(contact.Id);

            if (entity == null)
            {
                return new Contact();
            }

            entity.FirstName = contact.FirstName;
            entity.LastName = contact.LastName;
            entity.Email = contact.Email;
            entity.Phone = contact.Phone;
            entity.FullName = $"{contact.FirstName} {contact.LastName}";

            return _contactRepository.Update(entity);
        }

        
        public List<Note> GetAllTags()
        {
            var tags = _context.ContactNotes.ToList();
            return tags;
        }
    }
}

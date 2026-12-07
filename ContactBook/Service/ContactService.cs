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

        public void AddNote(int contactId, string value)
        {
            var contact = _contactRepository.GetById(contactId);

            if (contact == null)
                return;

            var newNote = new Note
            {
                Name = value,
                ContactId = contactId
            };

            _context.ContactNotes.Add(newNote);
            _context.SaveChanges();
        }
        public bool DeleteNote(int noteId)
        {
            var note = _context.ContactNotes.FirstOrDefault(n => n.Id == noteId);

            if (note == null)
            {
                return false;
            }

            _context.ContactNotes.Remove(note);
            _context.SaveChanges();

            return true;
        }
        public bool EditNote(int noteId, string value)
        {
            var note = _context.ContactNotes.FirstOrDefault(n => n.Id == noteId);

            if (note == null)
            {
                return false;
            }

            note.Name = value;
            _context.SaveChanges();

            return true;
        }
        public List<Note> GetAllTags()
        {
            var tags = _context.ContactNotes.ToList();
            return tags;
        }
    }
}

using ContactBook.Entities;
using ContactBook.Interface;
using Microsoft.EntityFrameworkCore;

namespace ContactBook.Service
{
    public class ContactService : IContactService
    {
        private readonly AppDbContext _context;
        public ContactService(AppDbContext context)
        {
            _context = context;
        }
        public Contact Add(Contact contact)
        {
            var book = new Entities.Contact();
            book.FirstName = contact.FirstName;
            book.LastName = contact.LastName;  
            book.Email = contact.Email;
            book.FullName = contact.FirstName + " " + contact.LastName;

            _context.Add(book);
            _context.SaveChanges();

            return contact;
        }   

        public bool Delete(int id)
        {
            var entity = _context.Contacts.FirstOrDefault(x => x.Id == id);
            if (entity == null)
            {
                return false;
            }

            _context.Contacts.Remove(entity);
            _context.SaveChanges();
            return true;
        }

        public List<Contact> GetAll()
        {
            var contacts = _context.Contacts
                .Include(c => c.ContactNote)
                .ToList();

            return contacts;
        }

        public Contact GetById(int id)
        {
            var contact = _context.Contacts
                .Include(c => c.ContactNote)
                .FirstOrDefault(c => c.Id == id);

            if (contact == null)
            {
                return new Contact();
            }

            return contact;
        }

        public Contact Update(Contact contact)
        {
            var entity = _context.Contacts.FirstOrDefault(x => x.Id == contact.Id);

            if (entity == null)
            {
                return new Contact();
            }

            entity.FirstName = contact.FirstName;
            entity.LastName = contact.LastName;
            entity.Email = contact.Email;
            entity.FullName = contact.FirstName + " " + contact.LastName;

            _context.Contacts.Update(entity);
            _context.SaveChanges();
            return contact;
        }

        public void AddNote(int contactId, string value)
        {
            var contact = _context.Contacts
                .FirstOrDefault(c => c.Id == contactId);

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
    }
}

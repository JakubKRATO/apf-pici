using ContactBook.Entities;
using ContactBook.Interface.Repositories;

namespace ContactBook.Repositories
{
    public class ContactRepo : IContactRepo {
        private readonly AppDbContext _context;
        public ContactRepo(AppDbContext context)
        {
            _context = context;
        }
        public List<Contact> GetAll()
        {
            return _context.Contacts.ToList();
        }
        public Contact GetById(int id)
        {
            return _context.Contacts.Find(id);
        }
        public Contact Add(Contact contact)
        {
            _context.Contacts.Add(contact);
            SaveChanges();
            return contact;
        }
        public Contact Update(Contact contact)
        {
            _context.Contacts.Update(contact);
            SaveChanges();
            return contact;
        }
        public bool Delete(Contact contactInput)
        {
            _context.Contacts.Remove(contactInput);
            SaveChanges();
            return true;
        }
        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}

using ContactBook.Entities;

namespace ContactBook.Interface.Repositories
{
    public interface IContactRepo
    {
        List<Contact> GetAll();
        Contact GetById(int id);
        Contact Add(Contact contact);
        Contact Update(Contact contact);
        bool Delete(Contact contact);
        void SaveChanges();
    }
}

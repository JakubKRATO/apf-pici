using ContactBook.Entities;
namespace ContactBook.Interface.Service
{
    public interface IContactService
    {
        List<Contact> GetAll();
        Contact GetById(int id);
        Contact Add(Contact contact);
        Contact Update(Contact contact);
        bool Delete(int id);

        void AddNote(int contactId, string note);
        bool DeleteNote(int noteId);
        bool EditNote(int noteId, string value);
        List<Note> GetAllTags();
    }
}

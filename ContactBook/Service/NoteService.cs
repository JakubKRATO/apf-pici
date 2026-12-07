using ContactBook.Entities;
using ContactBook.Interface.Repositories;
using ContactBook.Interface.Service;
using Microsoft.EntityFrameworkCore;

namespace ContactBook.Service
{
    public class NoteService : INoteService
    {
        private readonly AppDbContext _context;
        private readonly INoteService _noteRepository;

        public NoteService(AppDbContext context, INoteService noteRepository)
        {
            _context = context;
            _noteRepository = noteRepository;
        }
        public void AddNote(int contactId, string value)
        {
            var contact = _noteRepository.GetById(contactId);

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
